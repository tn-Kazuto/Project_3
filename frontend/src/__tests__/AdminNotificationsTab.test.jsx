import React from 'react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { AdminNotificationsTab } from '../pages/admin/tabs/AdminNotificationsTab';
import { notificationApi } from '../services/api';

vi.mock('../services/api', () => ({
  notificationApi: {
    getAdminPushStatus: vi.fn(),
    broadcastAdminNotification: vi.fn(),
  },
}));

describe('AdminNotificationsTab', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    notificationApi.getAdminPushStatus.mockResolvedValue({
      data: {
        success: true,
        data: {
          firebaseEnabled: true,
          webPushConfigured: true,
          emailConfigured: true,
          registeredDeviceCount: 5,
          webDeviceCount: 4,
          androidDeviceCount: 1,
          activeRecipientCount: 12,
        },
      },
    });
    notificationApi.broadcastAdminNotification.mockResolvedValue({
      data: {
        success: true,
        data: {
          recipientCount: 12,
          firebasePushEnabled: true,
          emailEnabled: true,
          emailsSentCount: 10,
        },
      },
    });
  });

  it('loads Firebase push status and submits an admin broadcast notification', async () => {
    render(<AdminNotificationsTab />);

    expect(await screen.findByText('12')).toBeInTheDocument();

    fireEvent.change(screen.getByLabelText(/Notification Title/i), {
      target: { value: 'New Masterclass' },
    });
    fireEvent.change(screen.getByLabelText(/Message/i), {
      target: { value: 'Join Chef James Thew live tonight.' },
    });
    fireEvent.click(screen.getByRole('button', { name: /Send Notification & Push/i }));

    await waitFor(() => {
      expect(notificationApi.broadcastAdminNotification).toHaveBeenCalledWith({
        title: 'New Masterclass',
        message: 'Join Chef James Thew live tonight.',
        category: 'GENERAL',
        audience: 'ALL',
        targetUrl: '/announcements',
        sendEmail: true,
      });
    });

    expect(
      await screen.findByText(/Sent to 12 recipient\(s\) in Notifications & Web \+ Firebase Push dispatched \+ 10 email\(s\) sent\./i)
    ).toBeInTheDocument();
  });
});
