import React from 'react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { AdminNotificationsTab } from '../pages/admin/tabs/AdminNotificationsTab';
import { notificationApi } from '../services/api';

vi.mock('../services/api', () => ({
  notificationApi: {
    getAdminPushStatus: vi.fn(),
    broadcastAdminNotification: vi.fn(),
    getAdminSchedules: vi.fn(),
    createAdminSchedule: vi.fn(),
    toggleAdminSchedule: vi.fn(),
    runAdminScheduleNow: vi.fn(),
    deleteAdminSchedule: vi.fn(),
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
    notificationApi.getAdminSchedules.mockResolvedValue({
      data: { success: true, data: [] },
    });
    notificationApi.createAdminSchedule.mockResolvedValue({
      data: {
        success: true,
        data: {
          scheduleId: 7,
          title: 'Monthly Contest Reminder',
          message: 'Submit your recipe before the 15th.',
          frequency: 'MONTHLY',
          dayOfMonth: 15,
          hourLocal: 9,
          minuteLocal: 0,
          audience: 'ALL',
          targetUrl: '/contests',
          isEnabled: true,
          lastTriggeredUtc: null,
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
    fireEvent.change(screen.getByLabelText(/^Message$/i), {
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

  it('creates a monthly recurring schedule from the admin UI', async () => {
    render(<AdminNotificationsTab />);

    expect(await screen.findByText(/No recurring schedules configured yet/i)).toBeInTheDocument();

    fireEvent.change(screen.getByLabelText(/Schedule Title/i), {
      target: { value: 'Monthly Contest Reminder' },
    });
    fireEvent.change(screen.getByLabelText(/Schedule Message/i), {
      target: { value: 'Submit your recipe before the 15th.' },
    });
    fireEvent.change(screen.getByLabelText(/Repeat Frequency/i), {
      target: { value: 'MONTHLY' },
    });
    fireEvent.change(screen.getByLabelText(/Day of Month/i), {
      target: { value: '15' },
    });
    fireEvent.click(screen.getByRole('button', { name: /Create Recurring Schedule/i }));

    await waitFor(() => {
      expect(notificationApi.createAdminSchedule).toHaveBeenCalledWith(
        expect.objectContaining({
          title: 'Monthly Contest Reminder',
          message: 'Submit your recipe before the 15th.',
          frequency: 'MONTHLY',
          dayOfMonth: 15,
          audience: 'ALL',
          targetUrl: '/announcements',
        })
      );
    });

    expect(await screen.findByText('Monthly Contest Reminder')).toBeInTheDocument();
    expect(screen.getByText(/Monthly on day 15 at 09:00/i)).toBeInTheDocument();
  });
});
