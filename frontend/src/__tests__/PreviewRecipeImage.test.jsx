import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { PreviewRecipeImage } from '../components/common/PreviewRecipeImage';
import { CULINARY_SVG_PLACEHOLDER } from '../pages/public/home/homeData';

describe('PreviewRecipeImage performance and safety', () => {
  // PERF-10 covers lazy loading in the list; upload resize dimensions need the QA media service.
  it('lazy-loads images and preserves accessible alternative text', () => {
    render(
      <MemoryRouter>
        <PreviewRecipeImage
          src="https://images.example.test/recipe.webp"
          alt="Roasted tomato soup"
          fallbackSrc={CULINARY_SVG_PLACEHOLDER}
        />
      </MemoryRouter>
    );

    const image = screen.getByRole('img', { name: 'Roasted tomato soup' });
    expect(image).toHaveAttribute('loading', 'lazy');
    expect(image).toHaveAttribute('src', 'https://images.example.test/recipe.webp');
    expect(image).toHaveAttribute('referrerpolicy', 'no-referrer');
  });

  it('uses the local placeholder for an unsafe external image URL', () => {
    render(
      <MemoryRouter>
        <PreviewRecipeImage
          src="javascript:alert(1)"
          alt="Recipe image"
          fallbackSrc={CULINARY_SVG_PLACEHOLDER}
        />
      </MemoryRouter>
    );

    expect(screen.getByRole('img', { name: 'Recipe image' })).toHaveAttribute(
      'src',
      CULINARY_SVG_PLACEHOLDER
    );
  });
});
