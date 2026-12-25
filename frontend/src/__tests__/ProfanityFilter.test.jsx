import React from 'react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { containsProfanity, PROFANITY_ERROR_MESSAGE } from '../utils/profanityFilter';
import { FeedbackPage } from '../pages/public/FeedbackPage';
import * as AuthContextModule from '../context/AuthContext';
import * as apiModule from '../services/api';

describe('profanityFilter', () => {
  it.each([
    'địt mẹ web lồn',
    'dit me web lon',
    'Đ.Ị.T mẹ',
    'đm cái web này',
    'vcl luôn',
    'con cac',
    'what the f*ck',
    'this is SHIT',
  ])('blocks offensive text: %s', (text) => {
    expect(containsProfanity(text)).toBe(true);
  });

  it.each([
    'Cho 1 lon sữa đặc vào nồi',
    'Gỏi bưởi tôm thịt',
    'Gỏi đu đủ bò khô',
    'Ướp các gia vị trong 30 phút',
    'Nấm shiitake xào bơ tỏi',
    'Classic cocktail with sea bass',
    'Món này rất ngon, cảm ơn đầu bếp!',
  ])('allows legitimate culinary text: %s', (text) => {
    expect(containsProfanity(text)).toBe(false);
  });

  it('checks multiple fields and ignores empty values', () => {
    expect(containsProfanity(null, undefined, '', 'Phở bò')).toBe(false);
    expect(containsProfanity('Phở bò', 'đéo ngon')).toBe(true);
  });
});

describe('FeedbackPage profanity guard', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      isAuthenticated: true,
      user: { fullName: 'Kiên Lê', email: 'kien@example.com' },
    });
  });

  it('blocks submission and does not call the API when the comment is vulgar', () => {
    const createSpy = vi.spyOn(apiModule.feedbackApi, 'create');

    render(
      <MemoryRouter>
        <FeedbackPage />
      </MemoryRouter>
    );

    fireEvent.change(screen.getByPlaceholderText(/Tell us what you love/i), {
      target: { value: 'địt mẹ web lồn' },
    });
    fireEvent.click(screen.getByRole('button', { name: /send feedback/i }));

    expect(screen.getByText(PROFANITY_ERROR_MESSAGE)).toBeInTheDocument();
    expect(createSpy).not.toHaveBeenCalled();
  });
});
