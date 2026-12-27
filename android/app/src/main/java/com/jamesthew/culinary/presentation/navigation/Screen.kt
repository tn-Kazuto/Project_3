package com.jamesthew.culinary.presentation.navigation

import android.net.Uri

sealed class Screen(val route: String) {
    object Home : Screen("home")
    object Login : Screen("login")
    object Register : Screen("register")
    object MyStudio : Screen("my_studio?tab={tab}") {
        fun createRoute(tab: Int = 0) = "my_studio?tab=$tab"
    }
    object Faq : Screen("faq")
    object Feedback : Screen("feedback")
    object AdminHub : Screen("admin_hub")
    object Notifications : Screen("notifications")
    object AccountAndPassword : Screen("account_and_password")
    object RenewVip : Screen("renew_vip")
    object RecipeDetail : Screen("recipe_detail/{recipeId}") {
        fun createRoute(recipeId: Int) = "recipe_detail/$recipeId"
    }
    object CookingMode : Screen("cooking_mode/{recipeId}/{recipeTitle}") {
        fun createRoute(recipeId: Int, recipeTitle: String) =
            "cooking_mode/$recipeId/${Uri.encode(recipeTitle)}"
    }
}
