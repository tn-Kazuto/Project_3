import React from 'react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { ContestsPage } from '../pages/public/ContestsPage';
import { ContestDetailPage } from '../pages/public/ContestDetailPage';
import * as apiModule from '../services/api';
import * as AuthContextModule from '../context/AuthContext';

vi.mock('../services/realtimeClient', () => ({
  subscribeToContestVotes: vi.fn(() => () => {}),
}));

const mockContests = [
  {
    contestId: 1,
    title: 'Grand Autumn Pasta Championship',
    description: 'Craft an authentic regional pasta. Winner receives a $1,500 Master Set.',
    contestType: 'RECIPE',
    startDate: '2026-01-01T00:00:00Z',
    endDate: '2027-12-31T23:59:59Z',
    isActive: true,
    creatorName: 'Chef James Thew',
    entryCount: 4,
  },
  {
    contestId: 2,
    title: 'Zero-Waste Kitchen Tip Challenge',
    description: 'Share your best kitchen tip. Winner receives a $500 copper cookware set.',
    contestType: 'TIP',
    startDate: '2025-01-01T00:00:00Z',
    endDate: '2025-02-01T23:59:59Z',
    isActive: false,
    creatorName: 'Chef James Thew',
    entryCount: 2,
  },
];

describe('Contest Arena UX Enhancements', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    vi.spyOn(apiModule.announcementApi, 'getAll').mockResolvedValue({
      data: { success: true, data: [] },
    });
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      isAuthenticated: true,
      user: { fullName: 'Kien Le', email: 'kien@example.com' },
    });
  });

  it('filters contests by status tab and search query on ContestsPage', async () => {
    vi.spyOn(apiModule.contestApi, 'getAll').mockResolvedValue({
      data: { success: true, data: mockContests },
    });
    vi.spyOn(apiModule.announcementApi, 'getAll').mockResolvedValue({
      data: {
        success: true,
        data: [
          {
            announcementId: 10,
            contestId: 2,
            winnerName: 'Sarah Jenkins',
            contestTitle: 'Zero-Waste Kitchen Tip Challenge',
          },
        ],
      },
    });

    render(
      <MemoryRouter>
        <ContestsPage />
      </MemoryRouter>
    );

    await waitFor(() => {
      expect(screen.getByRole('link', { name: 'Grand Autumn Pasta Championship' })).toBeInTheDocument();
      expect(screen.getByRole('link', { name: 'Zero-Waste Kitchen Tip Challenge' })).toBeInTheDocument();
    });

    // Hall of Fame renders winner
    expect(screen.getAllByText('Sarah Jenkins').length).toBeGreaterThanOrEqual(1);

    // Interactive Arena Command Deck tabs switch between Charter, Jury Scoring, and Protocol
    fireEvent.click(screen.getByRole('tab', { name: /Jury Scoring \(100%\)/i }));
    expect(screen.getByText(/Technique & Culinary Precision/i)).toBeInTheDocument();
    fireEvent.click(screen.getByRole('tab', { name: /How to Compete/i }));
    expect(screen.getByText(/Choose Your Arena/i)).toBeInTheDocument();

    // Filter to Closed contests only
    fireEvent.click(screen.getByRole('button', { name: /Closed \(1\)/i }));
    expect(screen.queryByRole('link', { name: 'Grand Autumn Pasta Championship' })).not.toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Zero-Waste Kitchen Tip Challenge' })).toBeInTheDocument();

    // Reset via All tab and search
    fireEvent.click(screen.getByRole('button', { name: /All \(2\)/i }));
    fireEvent.change(screen.getByLabelText(/Search contests/i), {
      target: { value: 'Pasta' },
    });
    expect(screen.getByRole('link', { name: 'Grand Autumn Pasta Championship' })).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: 'Zero-Waste Kitchen Tip Challenge' })).not.toBeInTheDocument();
  });

  it('renders ContestDetailPage with judging rubric, winner spotlight, and voting leaderboard', async () => {
    vi.spyOn(apiModule.contestApi, 'getById').mockResolvedValue({
      data: { success: true, data: mockContests[0] },
    });
    vi.spyOn(apiModule.contestApi, 'getCommunityEntries').mockResolvedValue({
      data: {
        success: true,
        data: [
          {
            entryId: 101,
            title: 'Hand-Rolled Tagliatelle al Tartufo',
            participantName: 'Marco Rossi',
            ingredients: '00 flour, farm eggs, black truffle',
            cookingProcedure: 'Knead and roll thin.',
            voteCount: 12,
            hasUserVoted: false,
            isWinner: false,
          },
        ],
      },
    });
    vi.spyOn(apiModule.announcementApi, 'getAll').mockResolvedValue({
      data: { success: true, data: [] },
    });

    render(
      <MemoryRouter initialEntries={['/contests/1']}>
        <Routes>
          <Route path="/contests/:id" element={<ContestDetailPage />} />
        </Routes>
      </MemoryRouter>
    );

    await waitFor(() => {
      expect(screen.getByRole('heading', { level: 1, name: /Grand Autumn Pasta Championship/i })).toBeInTheDocument();
    });

    expect(screen.getByText(/Judging Rubric/i)).toBeInTheDocument();
    expect(screen.getByText(/Culinary Technique & Execution/i)).toBeInTheDocument();
    expect(screen.getByText('Hand-Rolled Tagliatelle al Tartufo')).toBeInTheDocument();
    expect(screen.getByText('12 Votes')).toBeInTheDocument();
  });

  it('closes submissions and disables voting when a contest already has a declared winner', async () => {
    const activeContestWithWinner = {
      ...mockContests[0],
      contestId: 99,
      title: 'Vietnamese cooking competition',
      isActive: true,
    };

    vi.spyOn(apiModule.contestApi, 'getAll').mockResolvedValue({
      data: { success: true, data: [activeContestWithWinner] },
    });
    vi.spyOn(apiModule.announcementApi, 'getAll').mockResolvedValue({
      data: {
        success: true,
        data: [
          {
            announcementId: 55,
            contestId: 99,
            winnerName: 'Chef Minh',
            contestTitle: 'Vietnamese cooking competition',
          },
        ],
      },
    });
    vi.spyOn(apiModule.contestApi, 'getCommunityEntries').mockResolvedValue({
      data: {
        success: true,
        data: [
          {
            entryId: 201,
            title: 'Pho Bo Classic',
            participantName: 'Chef Minh',
            voteCount: 5,
            hasUserVoted: false,
            isWinner: true,
          },
        ],
      },
    });

    render(
      <MemoryRouter>
        <ContestsPage />
      </MemoryRouter>
    );

    await waitFor(() => {
      expect(screen.getByRole('link', { name: 'Vietnamese cooking competition' })).toBeInTheDocument();
    });

    expect(screen.getByRole('button', { name: /Contest has Closed/i })).toBeDisabled();
    expect(screen.getByText(/Winner Declared:/i)).toBeInTheDocument();

    fireEvent.click(screen.getByRole('button', { name: /View Entries & Vote/i }));
    await waitFor(() => {
      expect(screen.getByText('Pho Bo Classic')).toBeInTheDocument();
    });

    expect(screen.getByRole('button', { name: /Voting Closed/i })).toBeDisabled();
  });
});
