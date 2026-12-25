import React, { useState } from 'react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { ProfilePage } from '../pages/member/ProfilePage';
import { FeedbackPage } from '../pages/public/FeedbackPage';
import { AnnouncementsPage } from '../pages/public/AnnouncementsPage';
import { AdminDashboardNav } from '../pages/admin/components/AdminDashboardNav';
import { useDialogAccessibility } from '../hooks/useDialogAccessibility';
import { uploadMediaFile } from '../services/mediaUpload';
import {
  fetchWebPushConfig,
  resetFirebasePushCacheForTests,
} from '../services/firebaseMessaging';
import * as AuthContextModule from '../context/AuthContext';
import * as apiModule from '../services/api';

const AccessibleModalProbe = ({ onClose }) => {
  const [open, setOpen] = useState(false);
  const close = () => {
    onClose();
    setOpen(false);
  };
  const ref = useDialogAccessibility(open, close);
  return (
    <div>
      <button type="button" onClick={() => setOpen(true)}>Launch Modal</button>
      {open && (
        <div ref={ref} role="dialog" aria-modal="true" tabIndex="-1">
          <button type="button">Primary Action</button>
          <button type="button">Secondary Action</button>
        </div>
      )}
    </div>
  );
};

describe('11-frontend Register Matrix: UI-PROFILE, UI-CONTEST, UI-PUBLIC, UI-ADMIN, UI-A11Y, UI-REALTIME', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    resetFirebasePushCacheForTests();
  });

  it.each([
    { plan: 'ANNUAL', expectedLabel: 'Annual Pass', expectedPrice: '$100 / yr', daysOffset: 120 },
    { plan: 'MONTHLY', expectedLabel: 'Monthly Pass', expectedPrice: '$10 / mo', daysOffset: 5 },
  ])('UI-PROFILE renders membership tier $plan ($expectedLabel / $expectedPrice)', async ({ plan, expectedLabel, expectedPrice, daysOffset }) => {
    const endDate = new Date(Date.now() + daysOffset * 86_400_000).toISOString();
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: { userId: 42, fullName: 'Minh Tran', role: 'MEMBER', subscriptionPlan: plan },
      updateUser: vi.fn(),
    });
    vi.spyOn(apiModule.authApi, 'getProfile').mockResolvedValue({
      data: {
        success: true,
        data: {
          userId: 42,
          username: 'minh_tran',
          fullName: 'Minh Tran',
          email: 'minh@jamesthew.com',
          phone: '+84912345678',
          role: 'MEMBER',
          subscriptionPlan: plan,
          isSubscriptionActive: true,
          subscriptionStart: new Date(Date.now() - 10 * 86_400_000).toISOString(),
          subscriptionEnd: endDate,
          paymentHistory: [],
        },
      },
    });

    render(
      <MemoryRouter>
        <ProfilePage />
      </MemoryRouter>
    );

    expect((await screen.findAllByText(expectedLabel)).length).toBeGreaterThan(0);
    expect(screen.getAllByText(expectedPrice).length).toBeGreaterThan(0);
  });

  it('UI-PUBLIC FeedbackPage differentiates Guest fields and submits feedback cleanly', async () => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: null,
      isAuthenticated: false,
    });
    const submitSpy = vi.spyOn(apiModule.feedbackApi, 'create').mockResolvedValue({
      data: { success: true, data: { feedbackId: 301 } },
    });

    render(
      <MemoryRouter>
        <FeedbackPage />
      </MemoryRouter>
    );

    fireEvent.change(screen.getByPlaceholderText('Gordon Ramsay'), { target: { value: 'Lan Pham' } });
    fireEvent.change(screen.getByPlaceholderText('gordon@example.com'), { target: { value: 'lan@guest.vn' } });
    fireEvent.change(screen.getByPlaceholderText(/Tell us what you love/i), {
      target: { value: 'Loved the seasonal French stock guide!' },
    });
    fireEvent.click(screen.getByRole('button', { name: /Send Feedback to Chef James Thew/i }));

    expect(await screen.findByRole('heading', { name: /Feedback Received!/i })).toBeInTheDocument();
    expect(submitSpy).toHaveBeenCalledOnce();
  });

  it('UI-PUBLIC & UI-CONTEST AnnouncementsPage renders winner dispatch and editorial news', async () => {
    vi.spyOn(apiModule.announcementApi, 'getAll').mockResolvedValue({
      data: {
        success: true,
        data: [
          {
            announcementId: 71,
            title: 'Autumn Soup Grand Winner',
            content: 'Chef James congratulates our champion.',
            winnerName: 'Chef Khoa',
            contestTitle: 'Autumn Soup Cup',
            publishedAt: '2026-10-12T00:00:00Z',
          },
          {
            announcementId: 72,
            title: 'Winter Atelier Schedule',
            content: 'New live sessions every Saturday.',
            winnerName: null,
            publishedAt: '2026-11-01T00:00:00Z',
          },
        ],
      },
    });

    render(
      <MemoryRouter>
        <AnnouncementsPage />
      </MemoryRouter>
    );

    expect(await screen.findByText('Autumn Soup Grand Winner')).toBeInTheDocument();
    expect(screen.getByText('Winter Atelier Schedule')).toBeInTheDocument();
    expect(screen.getAllByText('Chef Khoa').length).toBeGreaterThan(0);
  });

  it.each([
    ['overview', 'Overview'],
    ['recipes', 'Recipes (14)'],
    ['tips', 'Cooking Tips (8)'],
    ['contests', 'Contests (3)'],
    ['announcements', 'Announcements (5)'],
    ['notifications', 'Notifications & Push'],
    ['feedback', 'Feedbacks (21)'],
    ['members', 'Members'],
  ])('UI-ADMIN AdminDashboardNav activates and dispatches tab "%s"', (tabKey, expectedLabel) => {
    const onTabChange = vi.fn();
    render(
      <AdminDashboardNav
        activeTab={tabKey}
        totalCounts={{ recipes: 14, tips: 8, contests: 3, announcements: 5, feedback: 21 }}
        onTabChange={onTabChange}
      />
    );

    const activeBtn = screen.getByRole('button', { name: expectedLabel });
    expect(activeBtn.className).toContain('active');
    fireEvent.click(activeBtn);
    expect(onTabChange).toHaveBeenCalledWith(tabKey);
  });

  it('UI-A11Y useDialogAccessibility traps Tab/Shift+Tab, closes on Escape, and restores focus', () => {
    const onClose = vi.fn();
    render(<AccessibleModalProbe onClose={onClose} />);

    const trigger = screen.getByRole('button', { name: 'Launch Modal' });
    trigger.focus();
    fireEvent.click(trigger);

    const primary = screen.getByRole('button', { name: 'Primary Action' });
    const secondary = screen.getByRole('button', { name: 'Secondary Action' });
    expect(primary).toHaveFocus();

    fireEvent.keyDown(primary, { key: 'Tab', shiftKey: true });
    expect(secondary).toHaveFocus();

    fireEvent.keyDown(secondary, { key: 'Tab' });
    expect(primary).toHaveFocus();

    fireEvent.keyDown(primary, { key: 'Escape' });
    expect(onClose).toHaveBeenCalledOnce();
    expect(trigger).toHaveFocus();
  });

  it.each([
    { kind: 'image', type: 'image/svg+xml', size: 1024, expectedError: 'Choose a supported image or video file.' },
    { kind: 'image', type: 'image/gif', size: 1024, expectedError: 'Choose a supported image or video file.' },
    { kind: 'video', type: 'image/webp', size: 1024, expectedError: 'Choose a supported image or video file.' },
    { kind: 'image', type: 'image/webp', size: 0, expectedError: 'The selected file must be at most 100 MB.' },
    { kind: 'video', type: 'video/mp4', size: 100 * 1024 * 1024 + 1, expectedError: 'The selected file must be at most 100 MB.' },
  ])('UI-REALTIME uploadMediaFile rejects invalid file ($kind / $type / $size B) before API call', async ({ kind, type, size, expectedError }) => {
    const ticketSpy = vi.spyOn(apiModule.mediaApi, 'createUploadTicket');
    const fakeFile = { name: 'bad.bin', type, size };

    await expect(uploadMediaFile(fakeFile, kind)).rejects.toThrow(expectedError);
    expect(ticketSpy).not.toHaveBeenCalled();
  });

  it('UI-REALTIME uploadMediaFile executes signed Cloudinary upload with credentials: omit and verifies completion', async () => {
    vi.spyOn(apiModule.mediaApi, 'createUploadTicket').mockResolvedValue({
      data: {
        success: true,
        data: {
          ticketId: '11111111-2222-3333-4444-555555555555',
          uploadUrl: 'https://api.cloudinary.com/v1_1/jamesthew/image/upload',
          fields: { public_id: 'jamesthew/users/42/abc', signature: 'signed123', timestamp: '1700000000', api_key: '999' },
        },
      },
    });

    const fetchSpy = vi.spyOn(globalThis, 'fetch').mockResolvedValue({
      ok: true,
      json: () => Promise.resolve({
        public_id: 'jamesthew/users/42/abc',
        signature: 'a'.repeat(40),
        resource_type: 'image',
        bytes: 2048,
        format: 'webp',
        version: 1700000001,
      }),
    });

    const completeSpy = vi.spyOn(apiModule.mediaApi, 'completeUpload').mockResolvedValue({
      data: {
        success: true,
        data: {
          secureUrl: 'https://res.cloudinary.com/jamesthew/image/upload/v1700000001/jamesthew/users/42/abc.webp',
        },
      },
    });

    const file = new Blob(['webp-bytes'], { type: 'image/webp' });
    Object.defineProperty(file, 'name', { value: 'dish.webp' });

    const secureUrl = await uploadMediaFile(file, 'image');
    expect(secureUrl).toContain('https://res.cloudinary.com/jamesthew/image/upload/');
    expect(fetchSpy).toHaveBeenCalledWith(
      'https://api.cloudinary.com/v1_1/jamesthew/image/upload',
      expect.objectContaining({ method: 'POST', credentials: 'omit' })
    );
    expect(completeSpy).toHaveBeenCalledOnce();
  });

  it('UI-REALTIME fetchWebPushConfig validates public Firebase config without leaking private keys', async () => {
    vi.spyOn(apiModule.notificationApi, 'getPushConfig').mockResolvedValueOnce({
      data: {
        success: true,
        data: {
          enabled: true,
          apiKey: 'AIzaSyPublicTestKey',
          projectId: 'jamesthew-qa',
          messagingSenderId: '123456',
          appId: '1:123456:web:abc',
          vapidKey: 'BVapidPublicTestKey',
        },
      },
    });

    const config = await fetchWebPushConfig();
    expect(config?.enabled).toBe(true);
    expect(config?.projectId).toBe('jamesthew-qa');
    expect(config).not.toHaveProperty('privateKey');
  });
});
