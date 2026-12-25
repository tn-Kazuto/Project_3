import React from 'react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { ContestsPage } from '../pages/public/ContestsPage';
import { AdminDashboardPage } from '../pages/admin/AdminDashboardPage';
import * as AuthContextModule from '../context/AuthContext';
import * as apiModule from '../services/api';

describe('Functional Phase F3 Tests - Contests & Judging System', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    vi.spyOn(apiModule.announcementApi, 'getAll').mockResolvedValue({
      data: { success: true, data: [] },
    });
  });

  const mockContest = {
    contestId: 501,
    title: 'Autumn Risotto Challenge 2026',
    description: 'Create your most innovative autumn risotto dish.',
    contestType: 'RECIPE',
    startDate: '2026-10-01T00:00:00Z',
    endDate: '2029-12-31T23:59:59Z',
    isActive: true,
    creatorName: 'Chef James Thew',
    entryCount: 3,
  };

  const mockEntry = {
    entryId: 801,
    contestId: 501,
    contestTitle: 'Autumn Risotto Challenge 2026',
    contestType: 'RECIPE',
    userId: null,
    submitterName: 'Marco Rossi',
    submitterEmail: 'marco@example.com',
    isGuest: true,
    title: 'Porcini & Truffle Risotto',
    ingredients: 'Carnaroli, Porcini mushrooms, Black truffle butter, Parmigiano',
    cookingProcedure: 'Slow cook with vegetable broth and finish with truffle butter.',
    tipContent: null,
    submittedAt: '2026-10-15T00:00:00Z',
    isWinner: false,
  };

  const pagedResponse = (items, pageSize = 10, page = 1) => ({
    data: {
      success: true,
      data: { items, totalCount: items.length, pageIndex: page, pageSize, totalPages: Math.ceil(items.length / pageSize) },
    },
  });

  const setupAdminPagedLists = () => {
    vi.spyOn(apiModule.recipeApi, 'getPaged').mockResolvedValue(pagedResponse([]));
    vi.spyOn(apiModule.tipApi, 'getPaged').mockResolvedValue(pagedResponse([]));
    vi.spyOn(apiModule.contestApi, 'getPaged').mockResolvedValue(pagedResponse([mockContest]));
    vi.spyOn(apiModule.contestApi, 'getSummary').mockResolvedValue({ data: { success: true, data: { totalContests: 1, activeContests: 1, totalSubmissions: 3 } } });
    vi.spyOn(apiModule.announcementApi, 'getPaged').mockResolvedValue(pagedResponse([]));
    vi.spyOn(apiModule.feedbackApi, 'getPaged').mockResolvedValue(pagedResponse([]));
  };

  it('TC_F3_FE_1 - ContestsPage opens entry modal and requires guest name/email for unauthenticated visitors', async () => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({ isAuthenticated: false, user: null });
    vi.spyOn(apiModule.contestApi, 'getAll').mockResolvedValue({
      data: { success: true, data: [mockContest] },
    });

    render(
      <MemoryRouter>
        <ContestsPage />
      </MemoryRouter>
    );

    await waitFor(() => {
      expect(screen.getByText('Autumn Risotto Challenge 2026')).toBeInTheDocument();
    });

    // Click "Submit Your Entry Now"
    const submitBtns = screen.getAllByRole('button', { name: /Submit Your Entry Now/i });
    fireEvent.click(submitBtns[0]);

    // Modal should be open
    await waitFor(() => {
      expect(screen.getByText(/Submit to: Autumn Risotto Challenge 2026/i)).toBeInTheDocument();
      expect(screen.getByPlaceholderText('e.g. John Doe')).toBeInTheDocument();
      expect(screen.getByPlaceholderText('john@example.com')).toBeInTheDocument();
    });
  });

  it('TC_F3_FE_2 - ContestsPage pre-fills submitter information for authenticated members', async () => {
    const memberUser = { fullName: 'Elena Rostova', email: 'elena@culinary.com' };
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({ isAuthenticated: true, user: memberUser });
    vi.spyOn(apiModule.contestApi, 'getAll').mockResolvedValue({
      data: { success: true, data: [mockContest] },
    });

    render(
      <MemoryRouter>
        <ContestsPage />
      </MemoryRouter>
    );

    await waitFor(() => {
      expect(screen.getByText('Autumn Risotto Challenge 2026')).toBeInTheDocument();
    });

    const submitBtns = screen.getAllByRole('button', { name: /Submit Your Entry Now/i });
    fireEvent.click(submitBtns[0]);

    await waitFor(() => {
      expect(screen.getByText(/Submit to: Autumn Risotto Challenge 2026/i)).toBeInTheDocument();
      expect(screen.getByText(/Submitting as registered member:/i)).toBeInTheDocument();
      expect(screen.getByText('Elena Rostova')).toBeInTheDocument();
    });
  });

  it('TC_F3_FE_3 - AdminDashboardPage displays contest entries and allows selecting a winner', async () => {
    const adminUser = { userId: 1, fullName: 'Chef James Thew', role: 'ADMIN' };
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({ isAuthenticated: true, isAdmin: true, user: adminUser });
    setupAdminPagedLists();

    vi.spyOn(apiModule.categoryApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });
    vi.spyOn(apiModule.recipeApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });
    vi.spyOn(apiModule.tipApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });
    vi.spyOn(apiModule.contestApi, 'getAll').mockResolvedValue({ data: { success: true, data: [mockContest] } });
    vi.spyOn(apiModule.announcementApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });
    vi.spyOn(apiModule.feedbackApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });

    vi.spyOn(apiModule.contestApi, 'getEntries').mockResolvedValue({
      ...pagedResponse([mockEntry]),
    });
    const selectWinnerSpy = vi.spyOn(apiModule.contestApi, 'selectWinner').mockResolvedValue({
      data: { success: true, data: { ...mockEntry, isWinner: true } },
    });

    render(
      <MemoryRouter>
        <AdminDashboardPage />
      </MemoryRouter>
    );

    await waitFor(() => {
      expect(screen.getByText('Chef James Thew Executive Dashboard')).toBeInTheDocument();
    });

    // Switch to Contests tab
    const contestsTabBtn = screen.getByRole('button', { name: /Contests/i });
    fireEvent.click(contestsTabBtn);

    await waitFor(() => {
      expect(screen.getByText('Autumn Risotto Challenge 2026')).toBeInTheDocument();
    });

    // Click "View Entries (3)"
    const viewEntriesBtn = screen.getByRole('button', { name: /View Entries/i });
    fireEvent.click(viewEntriesBtn);

    await waitFor(() => {
      expect(screen.getByText('Porcini & Truffle Risotto')).toBeInTheDocument();
    });

    expect(screen.getByText('Marco Rossi')).toBeInTheDocument();
    expect(screen.getByText('Guest')).toBeInTheDocument();

    // Click "Select Winner"
    const selectWinnerBtn = screen.getByRole('button', { name: /Select Winner/i });
    fireEvent.click(selectWinnerBtn);

    await waitFor(() => {
      expect(selectWinnerSpy).toHaveBeenCalledWith(801);
    });
  });

  it('TC_F3_FE_4 - Selecting winner opens Announcement modal with pre-populated content', async () => {
    const adminUser = { userId: 1, fullName: 'Chef James Thew', role: 'ADMIN' };
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({ isAuthenticated: true, isAdmin: true, user: adminUser });
    setupAdminPagedLists();

    vi.spyOn(apiModule.categoryApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });
    vi.spyOn(apiModule.recipeApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });
    vi.spyOn(apiModule.tipApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });
    vi.spyOn(apiModule.contestApi, 'getAll').mockResolvedValue({ data: { success: true, data: [mockContest] } });
    vi.spyOn(apiModule.announcementApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });
    vi.spyOn(apiModule.feedbackApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });

    vi.spyOn(apiModule.contestApi, 'getEntries').mockResolvedValue({
      ...pagedResponse([mockEntry]),
    });
    vi.spyOn(apiModule.contestApi, 'selectWinner').mockResolvedValue({
      data: { success: true, data: { ...mockEntry, isWinner: true } },
    });

    render(
      <MemoryRouter>
        <AdminDashboardPage />
      </MemoryRouter>
    );

    // Switch to Contests tab
    fireEvent.click(screen.getByRole('button', { name: /Contests/i }));

    await waitFor(() => {
      expect(screen.getByRole('button', { name: /View Entries/i })).toBeInTheDocument();
    });

    fireEvent.click(screen.getByRole('button', { name: /View Entries/i }));

    await waitFor(() => {
      expect(screen.getByRole('button', { name: /Select Winner/i })).toBeInTheDocument();
    });

    fireEvent.click(screen.getByRole('button', { name: /Select Winner/i }));

    // Announcement modal should pop up with pre-filled title
    await waitFor(() => {
      expect(screen.getByText('Publish Announcement')).toBeInTheDocument();
      expect(screen.getByDisplayValue(/Winner Declared: Autumn Risotto Challenge 2026!/i)).toBeInTheDocument();
    });
  });

  it('TC_F3_FE_5 - ContestsPage uploads photo, video, and document attachments when submitting an entry', async () => {
    const memberUser = { fullName: 'Kien Le', email: 'kien@culinary.com' };
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({ isAuthenticated: true, user: memberUser });
    vi.spyOn(apiModule.contestApi, 'getAll').mockResolvedValue({
      data: { success: true, data: [mockContest] },
    });
    vi.spyOn(apiModule.announcementApi, 'getAll').mockResolvedValue({
      data: { success: true, data: [] },
    });

    const uploadSpy = vi
      .spyOn(apiModule.uploadApi, 'uploadContestMedia')
      .mockResolvedValueOnce({
        data: {
          success: true,
          data: { url: '/api/upload/contests/dish-photo.jpg', originalFileName: 'pho-bo.jpg' },
        },
      })
      .mockResolvedValueOnce({
        data: {
          success: true,
          data: { url: '/api/upload/contests/cooking-demo.mp4', originalFileName: 'demo.mp4' },
        },
      })
      .mockResolvedValueOnce({
        data: {
          success: true,
          data: { url: '/api/upload/contests/recipe-notes.pdf', originalFileName: 'recipe-notes.pdf' },
        },
      });

    const submitSpy = vi.spyOn(apiModule.contestApi, 'submitEntry').mockResolvedValue({
      data: { success: true, data: { entryId: 501 } },
    });

    render(
      <MemoryRouter>
        <ContestsPage />
      </MemoryRouter>
    );

    await waitFor(() => {
      expect(screen.getByText('Autumn Risotto Challenge 2026')).toBeInTheDocument();
    });

    fireEvent.click(screen.getAllByRole('button', { name: /Submit Your Entry Now/i })[0]);

    fireEvent.change(screen.getByPlaceholderText(/Authentic Sicilian Truffle Risotto/i), {
      target: { value: 'Pho Bo Ha Noi Gia Truyen' },
    });
    fireEvent.change(screen.getByPlaceholderText(/- 200g Arborio rice/i), {
      target: { value: '- 1kg beef marrow bones\n- Star anise, cinnamon' },
    });
    fireEvent.change(screen.getByPlaceholderText(/Step 1: Sauté minced shallots/i), {
      target: { value: 'Step 1: Char ginger and shallots, simmer broth 8 hours.' },
    });

    // Attach Photo, Video, and PDF Document
    const photoFile = new File(['jpeg-data'], 'pho-bo.jpg', { type: 'image/jpeg' });
    fireEvent.change(screen.getByLabelText(/Dish \/ Presentation Photo/i), {
      target: { files: [photoFile] },
    });
    expect(await screen.findByText(/Photo attached/i)).toBeInTheDocument();

    const videoFile = new File(['mp4-data'], 'demo.mp4', { type: 'video/mp4' });
    fireEvent.change(screen.getByLabelText(/Cooking Demonstration Video/i), {
      target: { files: [videoFile] },
    });
    expect(await screen.findByText(/Video attached/i)).toBeInTheDocument();

    const pdfFile = new File(['%PDF-1.7'], 'recipe-notes.pdf', { type: 'application/pdf' });
    fireEvent.change(screen.getByLabelText(/Recipe Dossier \/ Notes File/i), {
      target: { files: [pdfFile] },
    });
    expect(await screen.findByText(/\[FILE\] recipe-notes\.pdf/i)).toBeInTheDocument();

    expect(uploadSpy).toHaveBeenCalledTimes(3);

    fireEvent.click(screen.getByRole('button', { name: /^Submit Entry$/i }));

    await waitFor(() => {
      expect(submitSpy).toHaveBeenCalledWith(
        mockContest.contestId,
        expect.objectContaining({
          title: 'Pho Bo Ha Noi Gia Truyen',
          imageUrl: '/api/upload/contests/dish-photo.jpg',
          videoUrl: '/api/upload/contests/cooking-demo.mp4',
          attachmentUrl: '/api/upload/contests/recipe-notes.pdf',
          attachmentName: expect.stringContaining('recipe-notes.pdf'),
        })
      );
    });

    expect(await screen.findByText(/Submission Received!/i)).toBeInTheDocument();
  });
});
