import React, { lazy, Suspense } from 'react';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import { Layout } from './components/common/Layout';
import { ProtectedRoute } from './components/common/ProtectedRoute';
import { ScrollToTop } from './components/common/ScrollToTop';
import { ErrorBoundary } from './components/common/ErrorBoundary';

const HomePage = lazy(() => import('./pages/public/HomePage'));
const LoginPage = lazy(() => import('./pages/auth/LoginPage'));
const RegisterPage = lazy(() => import('./pages/auth/RegisterPage'));
const RecipesPage = lazy(() => import('./pages/public/RecipesPage'));
const RecipeDetailPage = lazy(() => import('./pages/public/RecipeDetailPage'));
const MyRecipesPage = lazy(() => import('./pages/member/MyRecipesPage'));
const ContestsPage = lazy(() => import('./pages/public/ContestsPage'));
const ContestDetailPage = lazy(() => import('./pages/public/ContestDetailPage'));
const AnnouncementsPage = lazy(() => import('./pages/public/AnnouncementsPage'));
const FeedbackPage = lazy(() => import('./pages/public/FeedbackPage'));
const FaqPage = lazy(() => import('./pages/public/FaqPage'));
const ProfilePage = lazy(() => import('./pages/member/ProfilePage'));
const AdminDashboardPage = lazy(() => import('./pages/admin/AdminDashboardPage'));
const NotFoundPage = lazy(() => import('./pages/public/NotFoundPage'));

export const App = () => (
  <AuthProvider>
    <BrowserRouter>
      <ScrollToTop />
      <ErrorBoundary>
        <Suspense fallback={<div className="container py-5" role="status">Loading page…</div>}>
          <Routes>
          <Route path="/" element={<Layout />}>
            <Route index element={<HomePage />} />
            <Route path="login" element={<LoginPage />} />
            <Route path="register" element={<RegisterPage />} />
            <Route path="recipes" element={<RecipesPage />} />
            <Route path="recipes/:id" element={<RecipeDetailPage />} />
            <Route path="tips" element={<RecipesPage initialTab="tips" />} />
            <Route
              path="my-recipes"
              element={
                <ProtectedRoute requiredRole="MEMBER,CHEF,ADMIN">
                  <MyRecipesPage />
                </ProtectedRoute>
              }
            />
            <Route
              path="chef"
              element={
                <ProtectedRoute requiredRole="CHEF,ADMIN">
                  <MyRecipesPage />
                </ProtectedRoute>
              }
            />
            <Route path="contests" element={<ContestsPage />} />
            <Route path="contests/:id" element={<ContestDetailPage />} />
            <Route path="announcements" element={<AnnouncementsPage />} />
            <Route path="feedback" element={<FeedbackPage />} />
            <Route path="faqs" element={<FaqPage />} />
            <Route
              path="profile"
              element={
                <ProtectedRoute>
                  <ProfilePage />
                </ProtectedRoute>
              }
            />
            <Route
              path="admin/*"
              element={
                <ProtectedRoute requiredRole="ADMIN">
                  <AdminDashboardPage />
                </ProtectedRoute>
              }
            />
            <Route path="*" element={<NotFoundPage />} />
          </Route>
          </Routes>
        </Suspense>
      </ErrorBoundary>
    </BrowserRouter>
  </AuthProvider>
);

export default App;
