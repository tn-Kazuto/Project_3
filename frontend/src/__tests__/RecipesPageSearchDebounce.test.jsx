import { act, fireEvent, render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import * as AuthContextModule from '../context/AuthContext';
import * as apiModule from '../services/api';
import { RecipesPage } from '../pages/public/RecipesPage';

const successfulEmptyResponse = {
  data: { success: true, data: [] },
};

describe('RecipesPage search performance', () => {
  beforeEach(() => {
    vi.useFakeTimers();
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({ isAuthenticated: false });
    vi.spyOn(apiModule.categoryApi, 'getAll').mockResolvedValue(successfulEmptyResponse);
    vi.spyOn(apiModule.recipeApi, 'getAll').mockResolvedValue(successfulEmptyResponse);
    vi.spyOn(apiModule.tipApi, 'getAll').mockResolvedValue(successfulEmptyResponse);
  });

  afterEach(() => {
    vi.restoreAllMocks();
    vi.useRealTimers();
  });

  // PERF-11
  it('sends one search after 300 ms and aborts the previous list request', async () => {
    render(
      <MemoryRouter>
        <RecipesPage />
      </MemoryRouter>
    );

    await act(async () => {
      await Promise.resolve();
      await Promise.resolve();
    });

    const recipeRequests = apiModule.recipeApi.getAll;
    const initialRequestSignal = recipeRequests.mock.calls[0][1];
    recipeRequests.mockClear();
    apiModule.tipApi.getAll.mockClear();

    const searchInput = screen.getByPlaceholderText(/Search recipes by name, ingredient/i);
    fireEvent.change(searchInput, { target: { value: 'p' } });
    fireEvent.change(searchInput, { target: { value: 'pa' } });
    fireEvent.change(searchInput, { target: { value: 'pasta' } });

    await act(async () => {
      await vi.advanceTimersByTimeAsync(299);
    });
    expect(recipeRequests).not.toHaveBeenCalled();

    await act(async () => {
      await vi.advanceTimersByTimeAsync(1);
      await Promise.resolve();
      await Promise.resolve();
    });

    expect(recipeRequests).toHaveBeenCalledTimes(1);
    expect(recipeRequests.mock.calls[0][0]).toEqual(expect.objectContaining({ search: 'pasta' }));
    expect(initialRequestSignal.aborted).toBe(true);
    expect(apiModule.tipApi.getAll).toHaveBeenCalledTimes(1);
    expect(apiModule.tipApi.getAll.mock.calls[0][0]).toEqual(expect.objectContaining({ search: 'pasta' }));
  });
});
