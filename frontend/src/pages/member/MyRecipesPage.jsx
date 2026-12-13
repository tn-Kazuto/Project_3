import React, { useState, useEffect, useCallback, useRef } from 'react';
import { recipeApi, tipApi, categoryApi, uploadApi } from '../../services/api';
import { RecipeVideoField } from '../../components/common/RecipeVideoField';
import { useDialogAccessibility } from '../../hooks/useDialogAccessibility';
import { isSupportedRecipeVideoUrl } from '../../utils/recipeVideo';
import { getSafeMediaUrl } from '../../utils/safeUrl';
import { useAuth } from '../../context/AuthContext';
import { CulinarySkeleton } from '../../components/common/CulinarySkeleton';
import { PageBanner } from '../../components/common/PageBanner';

export const MyRecipesPage = () => {
  const { isAdmin, isChef } = useAuth();

  const [activeTab, setActiveTab] = useState('recipes'); // 'recipes' or 'tips'
  const effectiveTab = isChef ? 'recipes' : activeTab;
  const [recipes, setRecipes] = useState([]);
  const [tips, setTips] = useState([]);
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(true);

  // Scroll to top when activeTab changes
  useEffect(() => {
    if (typeof window !== 'undefined' && typeof window.scrollTo === 'function') {
      window.scrollTo({ top: 0, behavior: 'smooth' });
    }
  }, [activeTab]);

  // Modal State
  const [showModal, setShowModal] = useState(false);
  const [modalMode, setModalMode] = useState('create'); // 'create' or 'edit'
  const [editingId, setEditingId] = useState(null);

  // Form State
  const [formData, setFormData] = useState({
    title: '',
    categoryId: '',
    ingredients: '',
    cookingProcedure: '',
    imageUrl: '',
    videoUrl: '',
    thumbnailUrl: '',
    content: '',
    isFree: false,
  });

  const [formError, setFormError] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [uploadingImage, setUploadingImage] = useState(false);
  const [uploadError, setUploadError] = useState(null);
  const [uploadingVideo, setUploadingVideo] = useState(false);
  const [loadError, setLoadError] = useState('');
  const isMountedRef = useRef(false);
  const loadRequestIdRef = useRef(0);
  const recipeDialogRef = useDialogAccessibility(showModal, () => {
    if (!submitting && !uploadingImage && !uploadingVideo) setShowModal(false);
  });

  const handleFileUpload = async (e) => {
    const input = e.currentTarget;
    const file = input.files?.[0];
    input.value = '';
    if (!file) return;

    setUploadingImage(true);
    setUploadError(null);
    try {
      const res = await uploadApi.uploadImage(file, 'recipes');
      if (res.data?.success && res.data?.data?.url) {
        setFormData(prev => ({ ...prev, imageUrl: res.data.data.url }));
      } else {
        setUploadError(res.data?.message || 'Upload failed.');
      }
    } catch (err) {
      setUploadError(err.response?.data?.message || 'Failed to upload image. Please verify file format.');
    } finally {
      setUploadingImage(false);
    }
  };

  const loadData = useCallback(async () => {
    const requestId = ++loadRequestIdRef.current;
    setLoading(true);
    setLoadError('');
    try {
      const [recRes, tipRes, catRes] = await Promise.all([
        recipeApi.getMyRecipes(),
        isChef ? Promise.resolve({ data: { success: true, data: [] } }) : tipApi.getMyTips(),
        categoryApi.getAll(),
      ]);

      if (!recRes.data?.success || !Array.isArray(recRes.data.data)
        || !tipRes.data?.success || !Array.isArray(tipRes.data.data)
        || !catRes.data?.success || !Array.isArray(catRes.data.data)) {
        throw new Error('The content service returned an unsupported response.');
      }
      if (!isMountedRef.current || requestId !== loadRequestIdRef.current) return;
      setRecipes(recRes.data.data);
      setTips(tipRes.data.data);
      setCategories(catRes.data.data);
    } catch (err) {
      if (!isMountedRef.current || requestId !== loadRequestIdRef.current) return;
      console.error('Error loading member data:', err);
      setLoadError(
        isChef
          ? 'Could not load your recipes. Check your connection and try again.'
          : 'Could not load your recipes and tips. Check your connection and try again.'
      );
    } finally {
      if (isMountedRef.current && requestId === loadRequestIdRef.current) setLoading(false);
    }
  }, [isChef]);

  useEffect(() => {
    isMountedRef.current = true;
    loadData();
    return () => {
      isMountedRef.current = false;
      loadRequestIdRef.current += 1;
    };
  }, [loadData]);

  const openCreateModal = () => {
    setModalMode('create');
    setEditingId(null);
    setFormData({
      title: '',
      categoryId: categories.length > 0 ? categories[0].categoryId : '',
      ingredients: '',
      cookingProcedure: '',
      imageUrl: '',
      videoUrl: '',
      thumbnailUrl: '',
      content: '',
      isFree: false,
    });
    setFormError('');
    setShowModal(true);
  };

  const openEditModal = (item, isRecipe = true) => {
    setModalMode('edit');
    setEditingId(isRecipe ? item.recipeId : item.tipId);
    setFormData({
      title: item.title,
      categoryId: item.categoryId || (categories[0]?.categoryId ?? ''),
      ingredients: item.ingredients || '',
      cookingProcedure: item.cookingProcedure || '',
      imageUrl: item.imageUrl || '',
      videoUrl: item.videoUrl || '',
      thumbnailUrl: item.thumbnailUrl || '',
      content: item.content || '',
      isFree: item.isFree,
    });
    setFormError('');
    setShowModal(true);
  };

  const handleDelete = async (id, isRecipe = true) => {
    if (!window.confirm(`Are you sure you want to delete this ${isRecipe ? 'recipe' : 'tip'}?`)) {
      return;
    }

    try {
      if (isRecipe) {
        await recipeApi.delete(id);
      } else {
        await tipApi.delete(id);
      }
      loadData();
    } catch (err) {
      alert(err.response?.data?.message || 'Error deleting item');
    }
  };

  const handleFormSubmit = async (e) => {
    e.preventDefault();
    setFormError('');
    if (uploadingVideo || uploadingImage) {
      setFormError('Wait for media uploads to finish before saving.');
      return;
    }

    if (effectiveTab === 'recipes') {
      if (!formData.title.trim()) {
        setFormError('Recipe title is required.');
        return;
      }
      if (!formData.ingredients.trim()) {
        setFormError('Ingredients list is required.');
        return;
      }
      if (!formData.cookingProcedure.trim()) {
        setFormError('Cooking procedure is required.');
        return;
      }
      if (!isSupportedRecipeVideoUrl(formData.videoUrl)) {
        setFormError('Add a secure YouTube or Vimeo link, or a direct HTTPS video file.');
        return;
      }
    } else {
      if (!formData.title.trim()) {
        setFormError('Tip title is required.');
        return;
      }
      if (!formData.content.trim()) {
        setFormError('Tip content is required.');
        return;
      }
    }

    setSubmitting(true);

    try {
      if (effectiveTab === 'recipes') {
        const payload = {
          title: formData.title.trim(),
          categoryId: parseInt(formData.categoryId, 10),
          ingredients: formData.ingredients.trim(),
          cookingProcedure: formData.cookingProcedure.trim(),
          imageUrl: formData.imageUrl?.trim(),
          videoUrl: formData.videoUrl?.trim() || null,
          thumbnailUrl: formData.thumbnailUrl?.trim() || null,
          isFree: isAdmin ? formData.isFree : false,
        };

        if (modalMode === 'create') {
          await recipeApi.create(payload);
        } else {
          await recipeApi.update(editingId, payload);
        }
      } else {
        const payload = {
          title: formData.title.trim(),
          content: formData.content.trim(),
          isFree: isAdmin ? formData.isFree : false,
        };

        if (modalMode === 'create') {
          await tipApi.create(payload);
        } else {
          await tipApi.update(editingId, payload);
        }
      }

      setShowModal(false);
      loadData();
    } catch (err) {
      setFormError(err.response?.data?.message || err.message || 'Failed to save.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="container py-5 luxury-my-recipes">
      {/* 5-Star Hotel Haute Cuisine Header Banner */}
      <PageBanner
        tag="IV · REPERTOIRE MANAGEMENT"
        title={isAdmin ? 'Master Recipe & Tip Manager' : isChef ? 'Chef Recipe Studio' : 'My Recipes & Culinary Tips'}
        subtitle={
          isAdmin
            ? 'Upload, publish, mark as Free/Member-Only, and manage Chef James Thew creations'
            : isChef
              ? 'Publish and manage your culinary recipes'
              : 'Manage, edit, or remove recipes and tips you have contributed to the community'
        }
        imageUrl="https://images.unsplash.com/photo-1551183053-bf91a1d81141?auto=format&fit=crop&w=1600&q=80"
        className="mb-4"
      >
        <div className="mt-3">
          <button
            type="button"
            onClick={openCreateModal}
            className="btn btn-primary px-4 py-2 fw-semibold"
            style={{
              backgroundColor: 'var(--dp-color-accent)',
              color: '#000000',
              borderColor: 'var(--dp-color-accent)',
              letterSpacing: '0.14em',
              borderRadius: 0,
            }}
          >
            <span>+ Add New {effectiveTab === 'recipes' ? 'Recipe' : 'Cooking Tip'}</span>
          </button>
        </div>
      </PageBanner>

      {/* Tabs */}
      <div className="d-flex gap-2 mb-4 border-bottom pb-2" style={{ borderColor: 'var(--dp-color-rule)' }}>
        <button
          type="button"
          className="btn btn-sm px-4 py-2"
          style={{
            backgroundColor: effectiveTab === 'recipes' ? 'var(--dp-color-field)' : 'transparent',
            color: effectiveTab === 'recipes' ? 'var(--dp-color-on-field)' : 'var(--dp-color-ink)',
            borderColor: effectiveTab === 'recipes' ? 'var(--dp-color-field)' : 'var(--dp-color-rule)',
            letterSpacing: '0.12em',
            borderRadius: 0,
          }}
          onClick={() => setActiveTab('recipes')}
        >
          My Recipes ({recipes.length})
        </button>
        {!isChef && (
          <button
            type="button"
            className="btn btn-sm px-4 py-2"
            style={{
              backgroundColor: activeTab === 'tips' ? 'var(--dp-color-field)' : 'transparent',
              color: activeTab === 'tips' ? 'var(--dp-color-on-field)' : 'var(--dp-color-ink)',
              borderColor: activeTab === 'tips' ? 'var(--dp-color-field)' : 'var(--dp-color-rule)',
              letterSpacing: '0.12em',
              borderRadius: 0,
            }}
            onClick={() => setActiveTab('tips')}
          >
            My Tips ({tips.length})
          </button>
        )}
      </div>

      {loadError && (
        <div className="alert alert-warning d-flex flex-column flex-sm-row align-items-sm-center justify-content-between gap-3" role="alert">
          <span>{loadError}</span>
          <button type="button" className="btn btn-outline-secondary" onClick={loadData}>Try again</button>
        </div>
      )}

      {/* Content Table */}
      {loading ? (
        <div className="py-4">
          <CulinarySkeleton count={3} />
        </div>
      ) : loadError && (effectiveTab === 'recipes' ? recipes.length === 0 : tips.length === 0) ? null : effectiveTab === 'recipes' ? (
        <div
          className="p-0 mb-4"
          style={{
            backgroundColor: '#ffffff',
            border: '1px solid var(--dp-color-rule)',
          }}
        >
          <div className="table-responsive">
            <table className="table align-middle mb-0">
              <thead style={{ backgroundColor: 'var(--dp-color-ground-2)' }}>
                <tr>
                  <th scope="col" className="ps-4">Title</th>
                  <th scope="col">Category</th>
                  <th scope="col">Access Badge</th>
                  <th scope="col">Date Posted</th>
                  <th scope="col" className="text-end pe-4">Actions</th>
                </tr>
              </thead>
              <tbody>
                {recipes.length > 0 ? (
                  recipes.map((r) => (
                    <tr key={r.recipeId}>
                      <td className="ps-4">
                        <span className="fw-semibold text-dark brand-font" style={{ fontSize: '1.05rem' }}>{r.title}</span>
                      </td>
                      <td>
                        <span className="badge bg-light text-dark border font-monospace">{r.categoryName}</span>
                      </td>
                      <td>
                        <span
                          className="badge font-monospace"
                          style={{
                            backgroundColor: r.isFree ? '#1b4d3e' : 'var(--dp-color-field)',
                            color: '#ffffff',
                            borderRadius: 0,
                          }}
                        >
                          {r.isFree ? 'Free Access' : 'Members Only'}
                        </span>
                      </td>
                      <td className="small text-muted font-monospace">
                        {new Date(r.createdAt).toLocaleDateString()}
                      </td>
                      <td className="text-end pe-4">
                        <div className="d-flex justify-content-end gap-2">
                          <button
                            type="button"
                            onClick={() => openEditModal(r, true)}
                            className="btn btn-outline-secondary btn-sm font-monospace"
                            style={{ borderRadius: 0, fontSize: '0.8rem' }}
                            title="Edit Recipe"
                          >
                            Edit
                          </button>
                          <button
                            type="button"
                            onClick={() => handleDelete(r.recipeId, true)}
                            className="btn btn-outline-dark btn-sm font-monospace"
                            style={{ borderRadius: 0, borderColor: 'var(--dp-color-rule)', fontSize: '0.8rem' }}
                            title="Delete Recipe"
                          >
                            Delete
                          </button>
                        </div>
                      </td>
                    </tr>
                  ))
                ) : (
                  <tr>
                    <td colSpan="5" className="text-center py-5 text-muted small">
                      You have not published any recipes yet. Click "Add New Recipe" above to share!
                    </td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>
        </div>
      ) : (
        /* Tips Table */
        <div
          className="p-0 mb-4"
          style={{
            backgroundColor: '#ffffff',
            border: '1px solid var(--dp-color-rule)',
          }}
        >
          <div className="table-responsive">
            <table className="table align-middle mb-0">
              <thead style={{ backgroundColor: 'var(--dp-color-ground-2)' }}>
                <tr>
                  <th scope="col" className="ps-4">Tip Title</th>
                  <th scope="col">Content Preview</th>
                  <th scope="col">Access Badge</th>
                  <th scope="col">Date Posted</th>
                  <th scope="col" className="text-end pe-4">Actions</th>
                </tr>
              </thead>
              <tbody>
                {tips.length > 0 ? (
                  tips.map((t) => (
                    <tr key={t.tipId}>
                      <td className="ps-4">
                        <span className="fw-semibold text-dark brand-font" style={{ fontSize: '1.05rem' }}>{t.title}</span>
                      </td>
                      <td className="small text-secondary text-truncate" style={{ maxWidth: 300 }}>
                        {t.content}
                      </td>
                      <td>
                        <span
                          className="badge font-monospace"
                          style={{
                            backgroundColor: t.isFree ? '#1b4d3e' : 'var(--dp-color-field)',
                            color: '#ffffff',
                            borderRadius: 0,
                          }}
                        >
                          {t.isFree ? 'Free Access' : 'Members Only'}
                        </span>
                      </td>
                      <td className="small text-muted font-monospace">
                        {new Date(t.createdAt).toLocaleDateString()}
                      </td>
                      <td className="text-end pe-4">
                        <div className="d-flex justify-content-end gap-2">
                          <button
                            type="button"
                            onClick={() => openEditModal(t, false)}
                            className="btn btn-outline-secondary btn-sm font-monospace"
                            style={{ borderRadius: 0, fontSize: '0.8rem' }}
                            title="Edit Tip"
                          >
                            Edit
                          </button>
                          <button
                            type="button"
                            onClick={() => handleDelete(t.tipId, false)}
                            className="btn btn-outline-dark btn-sm font-monospace"
                            style={{ borderRadius: 0, borderColor: 'var(--dp-color-rule)', fontSize: '0.8rem' }}
                            title="Delete Tip"
                          >
                            Delete
                          </button>
                        </div>
                      </td>
                    </tr>
                  ))
                ) : (
                  <tr>
                    <td colSpan="5" className="text-center py-5 text-muted small">
                      You have not shared any tips yet.
                    </td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {/* Create / Edit Modal */}
      {showModal && (
        <div
          ref={recipeDialogRef}
          className="modal show d-block"
          role="dialog"
          aria-modal="true"
          aria-labelledby="my-recipe-dialog-title"
          style={{ backgroundColor: 'rgba(38, 35, 33, 0.7)' }}
          tabIndex="-1"
        >
          <div className="modal-dialog modal-dialog-centered modal-lg">
            <div
              className="modal-content"
              style={{
                backgroundColor: '#ffffff',
                border: '1px solid var(--dp-color-accent)',
                borderRadius: 0,
              }}
            >
              <div
                className="modal-header py-3 px-4"
                style={{
                  backgroundColor: 'var(--dp-color-field)',
                  color: 'var(--dp-color-on-field)',
                  borderBottom: '1px solid var(--dp-color-accent)',
                  borderRadius: 0,
                }}
              >
                <h5 id="my-recipe-dialog-title" className="modal-title brand-font text-white m-0" style={{ fontSize: '1.25rem' }}>
                  {modalMode === 'create' ? 'Create New' : 'Edit'}{' '}
                  {effectiveTab === 'recipes' ? 'Recipe' : 'Cooking Tip'}
                </h5>
                <button
                  type="button"
                  className="btn-close btn-close-white"
                  aria-label="Close"
                  onClick={() => setShowModal(false)}
                  disabled={submitting || uploadingImage || uploadingVideo}
                ></button>
              </div>

              <form onSubmit={handleFormSubmit}>
                <div className="modal-body p-4">
                  {formError && (
                    <div className="alert alert-danger small py-2 mb-3" role="alert" style={{ borderRadius: 0 }}>{formError}</div>
                  )}

                  {/* Common: Title */}
                  <div className="mb-3">
                    <label className="form-label small fw-semibold">Title *</label>
                    <input
                      type="text"
                      className="form-control"
                      style={{ borderColor: 'var(--dp-color-rule)' }}
                      placeholder={effectiveTab === 'recipes' ? 'e.g. Classic Beef Bourguignon' : 'e.g. How to Keep Herbs Fresh'}
                      value={formData.title}
                      onChange={(e) => setFormData({ ...formData, title: e.target.value })}
                      required
                    />
                  </div>

                  {effectiveTab === 'recipes' ? (
                    <>
                      {/* Category */}
                      <div className="mb-3">
                        <label className="form-label small fw-semibold">Category *</label>
                        <select
                          className="form-select"
                          style={{ borderColor: 'var(--dp-color-rule)' }}
                          value={formData.categoryId}
                          onChange={(e) => setFormData({ ...formData, categoryId: e.target.value })}
                          required
                        >
                          {categories.map((c) => (
                            <option key={c.categoryId} value={c.categoryId}>
                              {c.categoryName}
                            </option>
                          ))}
                        </select>
                      </div>

                      {/* Ingredients */}
                      <div className="mb-3">
                        <label className="form-label small fw-semibold">
                          Ingredients * (Separate by new line)
                        </label>
                        <textarea
                          className="form-control"
                          style={{ borderColor: 'var(--dp-color-rule)' }}
                          rows="4"
                          placeholder="2 lbs Beef chuck, cut in cubes&#10;1 bottle Red Burgundy Wine&#10;2 Carrots, sliced&#10;Fresh Thyme..."
                          value={formData.ingredients}
                          onChange={(e) => setFormData({ ...formData, ingredients: e.target.value })}
                          required
                        ></textarea>
                      </div>

                      {/* Cooking Procedure */}
                      <div className="mb-3">
                        <label className="form-label small fw-semibold">
                          Cooking Procedure * (Step-by-step instructions)
                        </label>
                        <textarea
                          className="form-control"
                          style={{ borderColor: 'var(--dp-color-rule)' }}
                          rows="5"
                          placeholder="Step 1: Pat beef dry and brown thoroughly in a Dutch oven.&#10;Step 2: Add wine and stock, bring to simmer.&#10;Step 3: Transfer to oven at 160C for 3 hours..."
                          value={formData.cookingProcedure}
                          onChange={(e) => setFormData({ ...formData, cookingProcedure: e.target.value })}
                          required
                        ></textarea>
                      </div>
                    </>
                  ) : (
                    /* Cooking Tip Content */
                    <div className="mb-3">
                      <label className="form-label small fw-semibold">Cooking Tip Content *</label>
                      <textarea
                        className="form-control"
                        style={{ borderColor: 'var(--dp-color-rule)' }}
                        rows="6"
                        placeholder="Detail your professional kitchen tip, knife skill advice, or seasoning technique..."
                        value={formData.content}
                        onChange={(e) => setFormData({ ...formData, content: e.target.value })}
                        required
                      ></textarea>
                    </div>
                  )}

                  {effectiveTab === 'recipes' && (
                    <div className="mb-3">
                      <RecipeVideoField
                        id="member-recipe-video"
                        value={formData.videoUrl}
                        onChange={(videoUrl) => setFormData((prev) => ({ ...prev, videoUrl }))}
                        onUploadStateChange={setUploadingVideo}
                        uploading={uploadingVideo}
                      />
                    </div>
                  )}

                  {/* Image Upload & URL */}
                  <div className="mb-3">
                    <label className="form-label small fw-semibold" htmlFor="member-recipe-image-url">Dish image URL</label>
                    <input
                      id="member-recipe-image-url"
                      type="text"
                      className="form-control form-control-sm mb-3"
                      style={{ borderColor: 'var(--dp-color-rule)' }}
                      placeholder="https://... or /api/upload/recipes/..."
                      value={formData.imageUrl}
                      onChange={(e) => setFormData({ ...formData, imageUrl: e.target.value })}
                    />

                    <label className="form-label small fw-semibold" htmlFor="member-recipe-image-upload">
                      {uploadingImage ? 'Uploading image…' : 'Or upload an image (JPEG, PNG, WebP, GIF; max 10 MB)'}
                    </label>
                    <input
                      id="member-recipe-image-upload"
                      type="file"
                      className="form-control"
                      accept="image/png,image/jpeg,image/webp,image/gif"
                      onChange={handleFileUpload}
                      disabled={uploadingImage}
                      aria-invalid={Boolean(uploadError)}
                      aria-describedby="member-recipe-image-help member-recipe-image-error"
                    />

                    <div id="member-recipe-image-error" className="mt-2" aria-live="polite">
                      {uploadError && <span className="text-danger small" role="alert">{uploadError}</span>}
                    </div>
                    <small id="member-recipe-image-help" className="form-text text-muted d-block mt-2" aria-live="polite">
                      {uploadingImage ? 'Keep this form open until the upload finishes.' : uploadError ? '' : 'Uploads are stored securely in Cloudinary.'}
                    </small>
                    {getSafeMediaUrl(formData.imageUrl) && (
                      <div className="mt-2 p-2 bg-light border d-flex align-items-center gap-3" style={{ borderColor: 'var(--dp-color-panel-line)' }}>
                        <div style={{ width: '80px', height: '60px', overflow: 'hidden', backgroundColor: '#e9ecef', flexShrink: 0 }}>
                          <img
                            src={getSafeMediaUrl(formData.imageUrl)}
                            alt="Recipe Preview"
                            className="w-100 h-100"
                            style={{ objectFit: 'cover' }}
                            onError={(e) => {
                              e.currentTarget.onerror = null;
                              e.currentTarget.src = 'https://images.unsplash.com/photo-1551183053-bf91a1d81141?auto=format&fit=crop&w=400&q=80';
                            }}
                          />
                        </div>
                        <div className="small font-monospace text-muted">
                          Live Image Preview
                        </div>
                      </div>
                    )}
                  </div>

                  {/* Admin Visibility Toggle */}
                  {isAdmin && (
                    <div
                      className="p-3 mb-3 d-flex align-items-center justify-content-between"
                      style={{
                        backgroundColor: 'var(--dp-color-ground-2)',
                        border: '1px solid var(--dp-color-panel-line)',
                      }}
                    >
                      <div>
                        <div className="fw-semibold small">
                          <span>Free Public Access</span>
                        </div>
                        <small className="text-muted">
                          Allow non-registered guests to view full ingredients and instructions
                        </small>
                      </div>
                      <div className="form-check form-switch m-0">
                        <input
                          className="form-check-input"
                          type="checkbox"
                          role="switch"
                          checked={formData.isFree}
                          onChange={(e) => setFormData({ ...formData, isFree: e.target.checked })}
                          style={{ cursor: 'pointer' }}
                        />
                      </div>
                    </div>
                  )}
                </div>

                <div className="modal-footer px-4 pb-4 pt-3 border-top" style={{ borderColor: 'var(--dp-color-rule)' }}>
                  <button
                    type="button"
                    className="btn btn-outline-secondary"
                    style={{ borderRadius: 0, letterSpacing: '0.12em' }}
                    onClick={() => setShowModal(false)}
                    disabled={submitting || uploadingImage || uploadingVideo}
                  >
                    Cancel
                  </button>
                  <button
                    type="submit"
                    className="btn btn-primary px-4 fw-semibold"
                    style={{
                      backgroundColor: 'var(--dp-color-field)',
                      color: 'var(--dp-color-on-field)',
                      letterSpacing: '0.14em',
                      borderRadius: 0,
                    }}
                    disabled={submitting || uploadingVideo || uploadingImage}
                  >
                    {uploadingImage || uploadingVideo ? 'Uploading media…' : submitting ? 'Saving...' : modalMode === 'create' ? 'Publish Item' : 'Save Changes'}
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default MyRecipesPage;
