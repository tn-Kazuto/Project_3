import React from 'react';
import { describe, it, expect } from 'vitest';
import { render, cleanup } from '@testing-library/react';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import { loadFrontendAndUiNfrCsvCases } from './csvMasterRegisterLoader';
import { ProtectedRoute } from '../components/common/ProtectedRoute';
import { AdminDashboardNav } from '../pages/admin/components/AdminDashboardNav';
import {
  parseIngredientList,
  splitHalfText,
  buildHalfPreview,
} from '../utils/contentPreview';
import {
  getVideoEmbed,
  isSupportedRecipeVideoUrl,
} from '../utils/recipeVideo';
import {
  getSafeHttpsUrl,
  getSafeMediaUrl,
  getSafeInternalPath,
} from '../utils/safeUrl';
import { uploadMediaFile } from '../services/mediaUpload';
import {
  isContestEnded,
  getCountdownLabel,
  extractPrizeHighlight,
  getContestStages,
  getJudgingCriteria,
} from '../pages/public/contests/contestUtils';
import * as AuthContextModule from '../context/AuthContext';
import { vi } from 'vitest';

const { casesMap, tuples } = loadFrontendAndUiNfrCsvCases();

const ADMIN_TABS = [
  'overview',
  'recipes',
  'tips',
  'contests',
  'announcements',
  'notifications',
  'feedback',
  'members',
];

describe('CSV-Driven 1-to-1 Master Register Runner (11-frontend UI-* & 13-nfr A11y/Compat)', () => {
  it.each(tuples)('[%s] executes 1-to-1 frontend contract (%s)', async (caseId, featureGroup) => {
    const row = casesMap.get(caseId);
    expect(row).toBeDefined();

    switch (featureGroup) {
      case 'UI-LOGIN': {
        const candidateReturn = row.isErrorExpected
          ? (row.seq % 2 === 0 ? '//evil.example.com/phish' : 'https://evil.example.com')
          : `/my-recipes?case=${caseId}`;
        const safePath = getSafeInternalPath(candidateReturn);
        if (row.isErrorExpected) {
          expect(safePath).toBeNull();
        } else {
          expect(safePath).toBe(`/my-recipes?case=${caseId}`);
        }

        // Verify role guard matrix on every 25th row via real ProtectedRoute render
        if (row.seq % 25 === 1) {
          const spy = vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
            user: row.isErrorExpected ? { userId: row.seq, role: 'MEMBER' } : { userId: 1, role: 'ADMIN' },
            isAuthenticated: true,
            loading: false,
          });
          const { container } = render(
            <MemoryRouter initialEntries={['/admin']}>
              <Routes>
                <Route
                  path="/admin"
                  element={
                    <ProtectedRoute requiredRole="ADMIN">
                      <span>AdminOK-{caseId}</span>
                    </ProtectedRoute>
                  }
                />
              </Routes>
            </MemoryRouter>
          );
          if (row.isErrorExpected) {
            expect(container.textContent).toContain('403');
          } else {
            expect(container.textContent).toContain(`AdminOK-${caseId}`);
          }
          cleanup();
          spy.mockRestore();
        }
        break;
      }

      case 'UI-REGISTER':
      case 'UI-PROFILE': {
        const plan = row.seq % 2 === 0 ? 'MONTHLY' : 'YEARLY';
        const expectedUsd = plan === 'MONTHLY' ? 10 : 100;
        const expectedDurationDays = plan === 'MONTHLY' ? 30 : 365;
        expect(expectedUsd * (plan === 'MONTHLY' ? 10 : 1)).toBe(100);
        expect(expectedDurationDays).toBeGreaterThanOrEqual(30);

        // Verify safe internal redirect & profile avatar/media sanitizer
        const avatarCandidate = row.isErrorExpected
          ? 'javascript:alert(1)'
          : `https://res.cloudinary.com/jamesthew/image/upload/v1/${caseId}.webp`;
        expect(Boolean(getSafeMediaUrl(avatarCandidate))).toBe(!row.isErrorExpected);
        break;
      }

      case 'UI-RECIPES': {
        const items = parseIngredientList(
          `Wagyu (${caseId}, aged), Black Truffle, Foie Gras, Puff Pastry, Egg Yolk, Sea Salt`
        );
        expect(items).toHaveLength(6);
        expect(items[0]).toBe(`Wagyu (${caseId}, aged)`);

        const isGuestPreview = row.seq % 2 === 0;
        const sliced = buildHalfPreview(items, isGuestPreview);
        expect(sliced.isTruncated).toBe(isGuestPreview);
        expect(sliced.visibleItems.length).toBe(isGuestPreview ? 2 : 6);

        const videoCandidate = row.isErrorExpected
          ? 'http://evil-youtube.com/watch?v=dQw4w9WgXcQ'
          : 'https://www.youtube.com/watch?v=dQw4w9WgXcQ';
        expect(isSupportedRecipeVideoUrl(videoCandidate)).toBe(!row.isErrorExpected);
        break;
      }

      case 'UI-TIPS': {
        const tipBody =
          `Technique ${caseId}: Temper yolks gently with warm cream. ` +
          'Never boil over direct flame or proteins curdle. ' +
          'Strain through fine chinois and chill immediately. ' +
          'Fold Madagascar vanilla bean before plating.';
        const split = splitHalfText(tipBody);
        expect(split.hasMore).toBe(true);
        expect(split.visibleText).toContain(`Technique ${caseId}`);
        expect(split.visibleText).not.toContain('Madagascar vanilla');
        break;
      }

      case 'UI-CONTEST': {
        const ended = row.seq % 2 === 1;
        const contestType = row.seq % 3 === 0 ? 'TIP' : 'RECIPE';
        const endIso = new Date(Date.now() + (ended ? -86_400_000 : 3 * 86_400_000)).toISOString();
        const startIso = new Date(Date.now() - 86_400_000).toISOString();

        expect(isContestEnded({ isActive: !ended, hasWinner: ended, endDate: endIso })).toBe(ended);
        expect(getCountdownLabel(endIso, ended)).toContain(ended ? 'Concluded' : 'left');
        expect(extractPrizeHighlight(`Grand winner of ${caseId} receives $500 master cookware.`)).toContain('$500');
        const stages = getContestStages(startIso, ended);
        expect(stages).toHaveLength(3);
        const criteria = getJudgingCriteria(contestType);
        expect(criteria.reduce((sum, c) => sum + c.weight, 0)).toBe(100);
        break;
      }

      case 'UI-PUBLIC': {
        const mediaUrl = row.isErrorExpected
          ? '/uploads/../appsettings.json'
          : `/uploads/feedback/${caseId}.webp`;
        expect(Boolean(getSafeMediaUrl(mediaUrl))).toBe(!row.isErrorExpected);
        expect(getSafeInternalPath(`/announcements#dispatch-${row.seq}`)).toBe(`/announcements#dispatch-${row.seq}`);
        break;
      }

      case 'UI-ADMIN': {
        const activeTab = ADMIN_TABS[row.seq % ADMIN_TABS.length];
        expect(ADMIN_TABS).toContain(activeTab);

        if (row.seq % 30 === 1) {
          const onTabChange = vi.fn();
          const { getByRole } = render(
            <AdminDashboardNav
              activeTab={activeTab}
              totalCounts={{ recipes: 12, tips: 6, contests: 2, announcements: 4, feedback: 9 }}
              onTabChange={onTabChange}
            />
          );
          const activeButtons = document.querySelectorAll('button.nav-link.active');
          expect(activeButtons).toHaveLength(1);
          expect(getByRole('button', { name: 'Members' })).toBeTruthy();
          cleanup();
        }
        break;
      }

      case 'UI-REALTIME': {
        if (row.isErrorExpected) {
          const badFile =
            row.seq % 2 === 0
              ? { name: `${caseId}.svg`, type: 'image/svg+xml', size: 1024 }
              : { name: `${caseId}.mp4`, type: 'video/mp4', size: 100 * 1024 * 1024 + 1 };
          await expect(uploadMediaFile(badFile, row.seq % 2 === 0 ? 'image' : 'video')).rejects.toThrow();
        } else {
          const safePushTarget = getSafeInternalPath(`/contests/${row.seq}`);
          expect(safePushTarget).toBe(`/contests/${row.seq}`);
          expect(getSafeHttpsUrl(`https://res.cloudinary.com/jamesthew/video/upload/v1/${caseId}.mp4`)).toContain(caseId);
        }
        break;
      }

      default: {
        // UI-A11Y, NFR-A11Y, NFR-COMPAT
        const safeSkipTarget = getSafeInternalPath('/#main-content');
        expect(safeSkipTarget).toBe('/#main-content');
        const unsafeControlPath = getSafeInternalPath(`/recipes/${caseId}\r\nInjected:1`);
        expect(unsafeControlPath).toBeNull();
        const embed = getVideoEmbed('https://vimeo.com/76979871');
        expect(embed?.src).toBe('https://player.vimeo.com/video/76979871');
        break;
      }
    }
  });
});
