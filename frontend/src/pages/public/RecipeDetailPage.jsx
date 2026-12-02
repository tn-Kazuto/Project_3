import React, { useState, useEffect } from 'react';
import { useParams, useLocation } from 'react-router-dom';
import { recipeApi, feedbackApi } from '../../services/api';
import { useAuth } from '../../context/AuthContext';
import { buildHalfPreview, parseIngredientList } from '../../utils/contentPreview';
import { RecipeDetailSkeleton } from './recipe-detail/RecipeDetailSkeleton';
import { RecipeDetailErrorState } from './recipe-detail/RecipeDetailErrorState';
import { RecipeDetailToolbar } from './recipe-detail/RecipeDetailToolbar';
import { RecipeHeroPanel } from './recipe-detail/RecipeHeroPanel';
import { RecipeIngredientsPanel } from './recipe-detail/RecipeIngredientsPanel';
import { RecipeProcedurePanel } from './recipe-detail/RecipeProcedurePanel';
import { RecipeFeedbackSection } from './recipe-detail/RecipeFeedbackSection';

export const RecipeDetailPage = () => {
  const { id } = useParams();
  const location = useLocation();
  const { isAuthenticated } = useAuth();

  const [recipe, setRecipe] = useState(null);
  const [feedbacks, setFeedbacks] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [accessDenied, setAccessDenied] = useState(false);
  const [copiedLink, setCopiedLink] = useState(false);

  useEffect(() => {
    let isMounted = true;
    const loadRecipeData = async () => {
      try {
        setLoading(true);
        const resRecipe = await recipeApi.getById(id);
        if (!isMounted) return;
        if (resRecipe.data?.success) {
          setError('');
          setAccessDenied(false);
          setRecipe(resRecipe.data.data);
          feedbackApi.getByRecipe(id).then((fbRes) => {
            if (isMounted && fbRes.data?.success) {
              setFeedbacks(fbRes.data.data);
            }
          }).catch(() => {});
        } else {
          setAccessDenied(false);
          setError(resRecipe.data?.message || 'Recipe not found');
        }
      } catch (err) {
        if (!isMounted) return;
        if (err.response?.status === 403) {
          setAccessDenied(true);
          setError(err.response?.data?.message || 'This recipe is exclusive to registered members. Please subscribe or log in to view.');
        } else {
          setAccessDenied(false);
          setError('Failed to load recipe details.');
        }
      } finally {
        if (isMounted) setLoading(false);
      }
    };

    loadRecipeData();
    return () => {
      isMounted = false;
    };
  }, [id]);

  const fetchRecipe = async () => {
    try {
      setLoading(true);
      setError('');
      setAccessDenied(false);
      const res = await recipeApi.getById(id);
      if (res.data?.success) {
        setRecipe(res.data.data);
      } else {
        setError(res.data?.message || 'Recipe not found');
      }
    } catch (err) {
      if (err.response?.status === 403) {
        setAccessDenied(true);
        setError(err.response?.data?.message || 'This recipe is exclusive to registered members. Please subscribe or log in to view.');
      } else {
        setAccessDenied(false);
        setError('Failed to load recipe details.');
      }
    } finally {
      setLoading(false);
    }
  };

  const fetchFeedbacks = async () => {
    try {
      const res = await feedbackApi.getByRecipe(id);
      if (res.data?.success) {
        setFeedbacks(res.data.data);
      }
    } catch (err) {
      console.error('Error fetching feedbacks:', err);
    }
  };

  const handleShareFacebook = async () => {
    if (!recipe) return;
    const currentUrl = window.location.href;
    const fbUrl = `https://www.facebook.com/sharer/sharer.php?u=${encodeURIComponent(currentUrl)}`;
    window.open(fbUrl, '_blank', 'width=600,height=500,scrollbars=yes,resizable=yes');

    try {
      const res = await recipeApi.share(recipe.recipeId, 'facebook');
      if (res.data?.success) {
        setRecipe((prev) => ({ ...prev, shareCount: res.data.data }));
      }
    } catch (err) {
      console.error('Failed to register share count:', err);
    }
  };

  const handleCopyLink = async () => {
    if (!recipe) return;
    try {
      if (navigator?.clipboard?.writeText) {
        await navigator.clipboard.writeText(window.location.href);
      }
      setCopiedLink(true);
      setTimeout(() => setCopiedLink(false), 3000);

      const res = await recipeApi.share(recipe.recipeId, 'link');
      if (res.data?.success) {
        setRecipe((prev) => ({ ...prev, shareCount: res.data.data }));
      }
    } catch (err) {
      console.error('Failed to copy link or increment share count:', err);
    }
  };

  const returnTo = { pathname: location.pathname, search: location.search, hash: location.hash };

  if (loading) {
    return <RecipeDetailSkeleton />;
  }

  if (error || !recipe) {
    return (
      <RecipeDetailErrorState
        accessDenied={accessDenied}
        error={error}
        isAuthenticated={isAuthenticated}
        returnTo={returnTo}
        onRetry={fetchRecipe}
      />
    );
  }

  // Split ingredients and steps cleanly and enforce the complimentary preview for unregistered visitors
  const ingredientList = parseIngredientList(recipe.ingredients);

  const stepList = String(recipe.cookingProcedure || '')
    .split(/\r?\n/)
    .map((s) => s.trim())
    .filter((s) => s.length > 0);
  const isPreview = recipe.accessLevel === 'PREVIEW' || (!recipe.isFree && !isAuthenticated);
  // Avoid double-slicing when the API already sanitized the content to the complimentary portion.
  const shouldClientTruncate = isPreview && !recipe.isContentTruncated;
  const ingredientPreview = buildHalfPreview(ingredientList, shouldClientTruncate);
  const stepPreview = buildHalfPreview(stepList, shouldClientTruncate);

  return (
    <div className="container py-5 luxury-recipe-detail">
      {/* 5-Star Printable Dossier Watermark */}
      <div className="recipe-print-watermark d-none d-print-block mb-4 pb-3 border-bottom border-dark text-center">
        <div className="roman-numeral mb-1" style={{ fontSize: '0.85rem' }}>
          CHEF JAMES THEW &middot; 5-STAR CULINARY ATELIER
        </div>
        <div className="brand-font h3 mb-1">Official Culinary Dossier</div>
        <div className="small font-monospace text-uppercase text-muted">Archival Kitchen Edition</div>
      </div>

      <RecipeDetailToolbar
        isPreview={isPreview}
        copiedLink={copiedLink}
        onShareFacebook={handleShareFacebook}
        onCopyLink={handleCopyLink}
        returnTo={returnTo}
      />

      {/* Recipe Header Card */}
      <div
        className="p-4 p-md-5 mb-5"
        style={{
          backgroundColor: 'var(--dp-color-surface)',
          border: '1px solid var(--dp-color-rule)',
        }}
      >
        <RecipeHeroPanel recipe={recipe} isPreview={isPreview} returnTo={returnTo} />

        <div className="row g-4 mt-2">
          <RecipeIngredientsPanel
            recipe={recipe}
            isPreview={isPreview}
            visibleIngredients={ingredientPreview.visibleItems}
            hiddenTeaser={ingredientPreview.hiddenTeaser}
            isAuthenticated={isAuthenticated}
            returnTo={returnTo}
          />
          <RecipeProcedurePanel
            isPreview={isPreview}
            visibleSteps={stepPreview.visibleItems}
            stepListLength={stepList.length}
            hiddenTeaser={stepPreview.hiddenTeaser}
            isAuthenticated={isAuthenticated}
            returnTo={returnTo}
          />
        </div>
      </div>

      <RecipeFeedbackSection
        recipeId={recipe.recipeId}
        feedbacks={feedbacks}
        isAuthenticated={isAuthenticated}
        onPosted={fetchFeedbacks}
      />
    </div>
  );
};

export default RecipeDetailPage;
