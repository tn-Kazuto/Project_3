import React from 'react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor, act } from '@testing-library/react';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import { Navbar } from '../components/common/Navbar';
import { ContestsPage } from '../pages/public/ContestsPage';
import * as AuthContextModule from '../context/AuthContext';
import * as apiModule from '../services/api';
import * as realtimeModule from '../services/realtimeClient';

describe('Pub/Sub Real-Time SignalR Integration', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    vi.spyOn(apiModule.announcementApi, 'getAll').mockResolvedValue({
      data: { success: true, data: [] },
    });
  });

  it('updates NotificationDropdown unread badge and list when SignalR pushes notificationReceived', async () => {
    let pushNotification = null;
    const unsubscribeSpy = vi.fn();

    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: { userId: 42, username: 'member_chef', fullName: 'Chef Elena', role: 'MEMBER' },
      token: 'test-jwt-token',
      isAuthenticated: true,
      isAdmin: false,
      isMember: true,
      logout: vi.fn(),
    });

    vi.spyOn(apiModule.notificationApi, 'getSummary').mockResolvedValue({
      data: {
        success: true,
        data: {
          unreadCount: 1,
          recentNotifications: [
            {
              notificationId: 101,
              title: 'Initial Notice',
              message: 'Welcome to the Atelier.',
              targetUrl: '/recipes',
              isRead: false,
              createdAt: '2026-11-25T10:00:00Z',
            },
          ],
        },
      },
    });

    vi.spyOn(realtimeModule, 'subscribeToNotifications').mockImplementation(({ onNotification }) => {
      pushNotification = onNotification;
      return unsubscribeSpy;
    });

    const { unmount } = render(
      <MemoryRouter>
        <Navbar />
      </MemoryRouter>
    );

    const badge = await screen.findByTestId('unread-badge');
    expect(badge).toHaveTextContent('1');
    expect(realtimeModule.subscribeToNotifications).toHaveBeenCalledTimes(1);

    await act(async () => {
      pushNotification({
        notificationId: 202,
        title: 'New recipe: Saffron Risotto',
        message: 'A new video was added to Italian.',
        targetUrl: '/recipes/99',
        isRead: false,
        createdAt: '2026-11-25T10:05:00Z',
      });
      // Duplicate eventId should be ignored idempotently
      pushNotification({
        notificationId: 202,
        title: 'New recipe: Saffron Risotto',
        message: 'A new video was added to Italian.',
        targetUrl: '/recipes/99',
        isRead: false,
        createdAt: '2026-11-25T10:05:00Z',
      });
    });

    expect(screen.getByTestId('unread-badge')).toHaveTextContent('2');

    fireEvent.click(screen.getByRole('button', { name: /Notifications/i }));
    expect(await screen.findByText('New recipe: Saffron Risotto')).toBeInTheDocument();

    unmount();
    expect(unsubscribeSpy).toHaveBeenCalledTimes(1);
  });

  it('updates ContestVotingModal tallies live and re-sorts entries on contestVoteUpdated', async () => {
    let pushVoteUpdate = null;
    let setLiveStatus = null;
    const unsubscribeSpy = vi.fn();

    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: null,
      token: null,
      isAuthenticated: false,
      isAdmin: false,
      loading: false,
    });

    vi.spyOn(apiModule.contestApi, 'getAll').mockResolvedValue({
      data: {
        success: true,
        data: [
          {
            contestId: 501,
            title: 'Winter Broth Challenge',
            description: 'Craft the clearest golden consommé.',
            contestType: 'RECIPE',
            startDate: '2026-11-01T00:00:00Z',
            endDate: '2026-12-31T00:00:00Z',
            creatorName: 'Chef James Thew',
            entryCount: 2,
          },
        ],
      },
    });

    vi.spyOn(apiModule.contestApi, 'getCommunityEntries').mockResolvedValue({
      data: {
        success: true,
        data: [
          { entryId: 11, contestId: 501, title: 'Duck Consomme', participantName: 'Chef A', voteCount: 10, hasUserVoted: false },
          { entryId: 12, contestId: 501, title: 'Mushroom Dashi', participantName: 'Chef B', voteCount: 9, hasUserVoted: false },
        ],
      },
    });

    vi.spyOn(realtimeModule, 'subscribeToContestVotes').mockImplementation(({ onVoteUpdated, onStatusChange }) => {
      pushVoteUpdate = onVoteUpdated;
      setLiveStatus = onStatusChange;
      return unsubscribeSpy;
    });

    const { unmount } = render(
      <MemoryRouter initialEntries={['/contests']}>
        <Routes>
          <Route path="/contests" element={<ContestsPage />} />
        </Routes>
      </MemoryRouter>
    );

    const viewEntriesBtn = await screen.findByText(/View Entries & Vote/i);
    fireEvent.click(viewEntriesBtn);

    expect(await screen.findByText('Duck Consomme')).toBeInTheDocument();
    expect(realtimeModule.subscribeToContestVotes).toHaveBeenCalledWith(
      expect.objectContaining({ contestId: 501 })
    );

    await act(async () => {
      setLiveStatus(true);
      pushVoteUpdate({ contestId: 501, entryId: 12, totalVotes: 15, votedAt: '2026-11-25T10:10:00Z' });
    });

    await waitFor(() => {
      expect(screen.getByText('Live Tally')).toBeInTheDocument();
      expect(screen.getByText('15')).toBeInTheDocument();
    });

    const headings = screen.getAllByRole('heading', { level: 4 }).map((el) => el.textContent);
    expect(headings[0]).toBe('Mushroom Dashi');
    expect(headings[1]).toBe('Duck Consomme');

    unmount();
    expect(unsubscribeSpy).toHaveBeenCalledTimes(1);
  });
});
