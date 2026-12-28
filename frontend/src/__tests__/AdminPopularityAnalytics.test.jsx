import React from 'react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { AdminPopularityAnalytics } from '../pages/admin/components/AdminPopularityAnalytics';
import { recipeApi, contestApi, feedbackApi } from '../services/api';

vi.mock('../services/api', () => ({
  recipeApi: {
    getPopularityAnalytics: vi.fn(),
  },
  contestApi: {
    getPopularityAnalytics: vi.fn(),
  },
  feedbackApi: {
    getPopularityAnalytics: vi.fn(),
  },
}));

const mockCatalogAnalytics = {
  totalRecipeViews: 420,
  totalTipViews: 150,
  totalRecipeShares: 38,
  totalRecipeFeedbacks: 24,
  topRecipes: [
    {
      recipeId: 101,
      title: 'Truffle Beef Wellington',
      authorId: 2,
      authorName: 'Chef Hoang Nam',
      categoryName: 'Main Course',
      isFree: false,
      contentType: 'VIDEO',
      viewCount: 240,
      shareCount: 20,
      feedbackCount: 12,
      engagementScore: 360,
      createdAt: '2026-12-20T00:00:00Z',
    },
    {
      recipeId: 102,
      title: 'Classic French Omelette',
      authorId: 1,
      authorName: 'Chef James Thew',
      categoryName: 'Breakfast',
      isFree: true,
      contentType: 'ARTICLE',
      viewCount: 180,
      shareCount: 18,
      feedbackCount: 12,
      engagementScore: 294,
      createdAt: '2026-12-18T00:00:00Z',
    },
  ],
  topTips: [
    {
      tipId: 11,
      title: 'How to Sear Scallops Without Sticking',
      authorId: 1,
      authorName: 'Chef James Thew',
      isFree: true,
      hasVideo: true,
      viewCount: 150,
      createdAt: '2026-12-19T00:00:00Z',
    },
  ],
  topCreators: [
    {
      authorId: 2,
      authorName: 'Chef Hoang Nam',
      recipeCount: 4,
      tipCount: 1,
      totalViews: 240,
      totalShares: 20,
      totalFeedbacks: 12,
      engagementScore: 360,
    },
  ],
};

const mockContestAnalytics = {
  totalContests: 3,
  totalEntries: 15,
  totalVotes: 95,
  topContests: [
    {
      contestId: 7,
      title: 'Winter Haute Cuisine Arena',
      contestType: 'RECIPE',
      isActive: true,
      entryCount: 10,
      totalVotes: 70,
    },
  ],
  topEntries: [
    {
      entryId: 55,
      contestId: 7,
      contestTitle: 'Winter Haute Cuisine Arena',
      title: 'Saffron Lobster Bisque',
      userId: 9,
      submitterName: 'Minh Anh',
      submitterEmail: 'minhanh@example.com',
      isGuest: false,
      isWinner: true,
      voteCount: 42,
    },
  ],
  topParticipants: [
    {
      userId: 9,
      submitterName: 'Minh Anh',
      submitterEmail: 'minhanh@example.com',
      isGuest: false,
      entryCount: 2,
      totalVotes: 55,
      winCount: 1,
    },
  ],
};

const mockCommunityAnalytics = {
  totalFeedbacks: 24,
  totalShares: 38,
  overallAverageRating: 4.8,
  topReviewedRecipes: [],
  topReviewers: [
    {
      userId: 12,
      senderName: 'Lan Phuong',
      senderEmail: 'lan@example.com',
      isGuest: false,
      reviewCount: 7,
      averageRating: 4.9,
      mediaCount: 3,
    },
  ],
};

describe('AdminPopularityAnalytics', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('renders popularity leaderboards and lets admin filter scopes and people groups', async () => {
    recipeApi.getPopularityAnalytics.mockResolvedValue({
      data: { success: true, data: mockCatalogAnalytics },
    });
    contestApi.getPopularityAnalytics.mockResolvedValue({
      data: { success: true, data: mockContestAnalytics },
    });
    feedbackApi.getPopularityAnalytics.mockResolvedValue({
      data: { success: true, data: mockCommunityAnalytics },
    });

    render(
      <MemoryRouter>
        <AdminPopularityAnalytics />
      </MemoryRouter>
    );

    expect(screen.getByText(/Calculating platform popularity statistics/i)).toBeInTheDocument();

    await waitFor(() => {
      expect(screen.getByText('Truffle Beef Wellington')).toBeInTheDocument();
    });

    expect(screen.getByText('How to Sear Scallops Without Sticking')).toBeInTheDocument();
    expect(screen.getByText('Winter Haute Cuisine Arena')).toBeInTheDocument();
    expect(screen.getByText('Chef Hoang Nam')).toBeInTheDocument();

    // Switch people tab to Contestants & Reviewers
    fireEvent.click(screen.getByRole('button', { name: 'Contestants' }));
    expect(screen.getByText('Minh Anh')).toBeInTheDocument();

    fireEvent.click(screen.getByRole('button', { name: 'Reviewers' }));
    expect(screen.getByText('Lan Phuong')).toBeInTheDocument();

    // Switch scope to Top Cooking Tips only
    fireEvent.click(screen.getByRole('button', { name: 'Top Cooking Tips' }));
    expect(screen.getByText('How to Sear Scallops Without Sticking')).toBeInTheDocument();
    expect(screen.queryByText('Truffle Beef Wellington')).not.toBeInTheDocument();
  });

  it('renders error state and retries when all analytics calls fail', async () => {
    recipeApi.getPopularityAnalytics.mockRejectedValueOnce(new Error('Network error'));
    contestApi.getPopularityAnalytics.mockRejectedValueOnce(new Error('Network error'));
    feedbackApi.getPopularityAnalytics.mockRejectedValueOnce(new Error('Network error'));

    render(
      <MemoryRouter>
        <AdminPopularityAnalytics />
      </MemoryRouter>
    );

    await waitFor(() => {
      expect(screen.getByRole('alert')).toBeInTheDocument();
    });

    recipeApi.getPopularityAnalytics.mockResolvedValueOnce({
      data: { success: true, data: mockCatalogAnalytics },
    });
    contestApi.getPopularityAnalytics.mockResolvedValueOnce({
      data: { success: true, data: mockContestAnalytics },
    });
    feedbackApi.getPopularityAnalytics.mockResolvedValueOnce({
      data: { success: true, data: mockCommunityAnalytics },
    });

    fireEvent.click(screen.getByRole('button', { name: /Retry/i }));

    await waitFor(() => {
      expect(screen.getByText('Truffle Beef Wellington')).toBeInTheDocument();
    });
  });
});
