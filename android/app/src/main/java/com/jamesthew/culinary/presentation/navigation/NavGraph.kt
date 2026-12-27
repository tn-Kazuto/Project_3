package com.jamesthew.culinary.presentation.navigation

import android.net.Uri
import androidx.compose.runtime.Composable
import androidx.hilt.navigation.compose.hiltViewModel
import androidx.navigation.NavHostController
import androidx.navigation.NavType
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.rememberNavController
import androidx.navigation.navArgument
import com.jamesthew.culinary.presentation.account.AccountAndPasswordScreen
import com.jamesthew.culinary.presentation.account.AccountSettingsViewModel
import com.jamesthew.culinary.presentation.account.RenewVipScreen
import com.jamesthew.culinary.presentation.auth.AuthViewModel
import com.jamesthew.culinary.presentation.auth.LoginScreen
import com.jamesthew.culinary.presentation.auth.RegisterScreen
import com.jamesthew.culinary.presentation.community.AdminHubScreen
import com.jamesthew.culinary.presentation.community.CommunityViewModel
import com.jamesthew.culinary.presentation.community.FaqScreen
import com.jamesthew.culinary.presentation.community.FeedbackScreen
import com.jamesthew.culinary.presentation.home.HomeScreen
import com.jamesthew.culinary.presentation.home.HomeViewModel
import com.jamesthew.culinary.presentation.notifications.NotificationsScreen
import com.jamesthew.culinary.presentation.notifications.NotificationsViewModel
import com.jamesthew.culinary.presentation.recipe.CookingModeScreen
import com.jamesthew.culinary.presentation.recipe.RecipeDetailScreen
import com.jamesthew.culinary.presentation.recipe.RecipeDetailViewModel
import com.jamesthew.culinary.presentation.studio.MyRecipesScreen
import com.jamesthew.culinary.presentation.studio.MyRecipesViewModel

@Composable
fun AppNavGraph(
    navController: NavHostController = rememberNavController()
) {
    NavHost(
        navController = navController,
        startDestination = Screen.Home.route
    ) {
        composable(Screen.Home.route) {
            val homeViewModel: HomeViewModel = hiltViewModel()
            HomeScreen(
                viewModel = homeViewModel,
                onNavigateToLogin = { navController.navigate(Screen.Login.route) },
                onNavigateToRegister = { navController.navigate(Screen.Register.route) },
                onOpenRecipeDetail = { recipeId ->
                    navController.navigate(Screen.RecipeDetail.createRoute(recipeId))
                },
                onStartCookingMode = { recipeId, title ->
                    navController.navigate(Screen.CookingMode.createRoute(recipeId, title))
                },
                onOpenMyStudio = { tab -> navController.navigate(Screen.MyStudio.createRoute(tab)) },
                onOpenFaq = { navController.navigate(Screen.Faq.route) },
                onOpenFeedback = { navController.navigate(Screen.Feedback.route) },
                onOpenAdminHub = { navController.navigate(Screen.AdminHub.route) },
                onOpenNotifications = { navController.navigate(Screen.Notifications.route) },
                onOpenAccountAndPassword = { navController.navigate(Screen.AccountAndPassword.route) },
                onOpenRenewVip = { navController.navigate(Screen.RenewVip.route) }
            )
        }

        composable(Screen.Login.route) {
            val authViewModel: AuthViewModel = hiltViewModel()
            LoginScreen(
                viewModel = authViewModel,
                onLoginSuccess = {
                    navController.navigate(Screen.Home.route) {
                        popUpTo(Screen.Home.route) { inclusive = true }
                    }
                },
                onNavigateToRegister = { navController.navigate(Screen.Register.route) },
                onContinueAsGuest = { navController.popBackStack() }
            )
        }

        composable(Screen.Register.route) {
            val authViewModel: AuthViewModel = hiltViewModel()
            RegisterScreen(
                viewModel = authViewModel,
                onRegisterSuccess = {
                    navController.navigate(Screen.Home.route) {
                        popUpTo(Screen.Home.route) { inclusive = true }
                    }
                },
                onBackToLogin = { navController.popBackStack() }
            )
        }

        composable(
            route = Screen.MyStudio.route,
            arguments = listOf(navArgument("tab") { type = NavType.IntType; defaultValue = 0 })
        ) { backStackEntry ->
            val initialTab = backStackEntry.arguments?.getInt("tab") ?: 0
            val studioViewModel: MyRecipesViewModel = hiltViewModel()
            MyRecipesScreen(
                viewModel = studioViewModel,
                initialTab = initialTab,
                onBack = { navController.popBackStack() },
                onOpenRecipeDetail = { recipeId ->
                    navController.navigate(Screen.RecipeDetail.createRoute(recipeId))
                }
            )
        }

        composable(Screen.Faq.route) {
            val communityViewModel: CommunityViewModel = hiltViewModel()
            FaqScreen(
                viewModel = communityViewModel,
                onBack = { navController.popBackStack() }
            )
        }

        composable(Screen.Feedback.route) {
            val communityViewModel: CommunityViewModel = hiltViewModel()
            FeedbackScreen(
                viewModel = communityViewModel,
                onBack = { navController.popBackStack() }
            )
        }

        composable(Screen.AdminHub.route) {
            val communityViewModel: CommunityViewModel = hiltViewModel()
            AdminHubScreen(
                viewModel = communityViewModel,
                onBack = { navController.popBackStack() },
                onOpenStudio = { navController.navigate(Screen.MyStudio.createRoute(0)) }
            )
        }

        composable(Screen.Notifications.route) {
            val notificationsViewModel: NotificationsViewModel = hiltViewModel()
            NotificationsScreen(
                viewModel = notificationsViewModel,
                onBack = { navController.popBackStack() },
                onOpenRecipeDetail = { recipeId ->
                    navController.navigate(Screen.RecipeDetail.createRoute(recipeId))
                }
            )
        }

        composable(Screen.AccountAndPassword.route) {
            val accountSettingsViewModel: AccountSettingsViewModel = hiltViewModel()
            AccountAndPasswordScreen(
                viewModel = accountSettingsViewModel,
                onBack = { navController.popBackStack() }
            )
        }

        composable(Screen.RenewVip.route) {
            val accountSettingsViewModel: AccountSettingsViewModel = hiltViewModel()
            RenewVipScreen(
                viewModel = accountSettingsViewModel,
                onBack = { navController.popBackStack() }
            )
        }

        composable(
            route = Screen.RecipeDetail.route,
            arguments = listOf(navArgument("recipeId") { type = NavType.IntType })
        ) { backStackEntry ->
            val recipeId = backStackEntry.arguments?.getInt("recipeId") ?: 0
            val detailViewModel: RecipeDetailViewModel = hiltViewModel()
            RecipeDetailScreen(
                recipeId = recipeId,
                viewModel = detailViewModel,
                onBack = { navController.popBackStack() },
                onStartCookingMode = { id, title ->
                    navController.navigate(Screen.CookingMode.createRoute(id, title))
                }
            )
        }

        composable(
            route = Screen.CookingMode.route,
            arguments = listOf(
                navArgument("recipeId") { type = NavType.IntType },
                navArgument("recipeTitle") { type = NavType.StringType }
            )
        ) { backStackEntry ->
            val recipeId = backStackEntry.arguments?.getInt("recipeId") ?: 0
            val encodedTitle = backStackEntry.arguments?.getString("recipeTitle") ?: "Recipe"
            val title = Uri.decode(encodedTitle)
            val detailViewModel: RecipeDetailViewModel = hiltViewModel()
            CookingModeScreen(
                recipeId = recipeId,
                recipeTitle = title,
                viewModel = detailViewModel,
                onClose = { navController.popBackStack() }
            )
        }
    }
}
