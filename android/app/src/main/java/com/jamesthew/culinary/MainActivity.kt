package com.jamesthew.culinary

import android.Manifest
import android.content.Intent
import android.content.pm.PackageManager
import android.os.Build
import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.material3.Surface
import androidx.compose.runtime.CompositionLocalProvider
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.core.content.ContextCompat
import androidx.lifecycle.lifecycleScope
import androidx.navigation.compose.rememberNavController
import com.jamesthew.culinary.core.datastore.TokenManager
import com.jamesthew.culinary.core.i18n.LocalAppStrings
import com.jamesthew.culinary.core.i18n.stringsForLanguage
import com.jamesthew.culinary.core.notifications.JamesThewFirebaseMessagingService
import com.jamesthew.culinary.core.theme.JamesThewTheme
import com.jamesthew.culinary.core.theme.LuxuryCharcoal
import com.jamesthew.culinary.data.repository.PushTokenRepository
import com.jamesthew.culinary.presentation.navigation.AppNavGraph
import com.jamesthew.culinary.presentation.navigation.Screen
import dagger.hilt.android.AndroidEntryPoint
import kotlinx.coroutines.launch
import javax.inject.Inject

@AndroidEntryPoint
class MainActivity : ComponentActivity() {

    @Inject
    lateinit var pushTokenRepository: PushTokenRepository

    @Inject
    lateinit var tokenManager: TokenManager

    private var pendingTargetUrl by mutableStateOf<String?>(null)
    private var pendingTitle by mutableStateOf<String?>(null)

    private val notificationPermissionLauncher = registerForActivityResult(
        ActivityResultContracts.RequestPermission()
    ) { granted ->
        if (granted) {
            lifecycleScope.launch {
                pushTokenRepository.syncCurrentDeviceToken()
            }
        }
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        extractNotificationTarget(intent)
        requestNotificationPermissionIfNeeded()

        setContent {
            val languageCode by tokenManager.languageFlow.collectAsState(initial = TokenManager.LANG_EN)
            CompositionLocalProvider(LocalAppStrings provides stringsForLanguage(languageCode)) {
                JamesThewTheme {
                    Surface(
                        modifier = Modifier.fillMaxSize(),
                        color = LuxuryCharcoal
                    ) {
                        val navController = rememberNavController()
                        AppNavGraph(navController = navController)

                        LaunchedEffect(pendingTargetUrl) {
                            val targetUrl = pendingTargetUrl ?: return@LaunchedEffect
                            val title = (pendingTitle ?: "Recipe").replace("/", " ").ifBlank { "Recipe" }
                            val recipeMatch = Regex("^/recipes/(\\d+)$").find(targetUrl)
                            if (recipeMatch != null) {
                                val recipeId = recipeMatch.groupValues[1].toIntOrNull()
                                if (recipeId != null) {
                                    navController.navigate(Screen.CookingMode.createRoute(recipeId, title))
                                }
                            }
                            pendingTargetUrl = null
                            pendingTitle = null
                        }
                    }
                }
            }
        }
    }

    override fun onNewIntent(intent: Intent) {
        super.onNewIntent(intent)
        setIntent(intent)
        extractNotificationTarget(intent)
    }

    private fun extractNotificationTarget(sourceIntent: Intent?) {
        val url = sourceIntent?.getStringExtra(JamesThewFirebaseMessagingService.EXTRA_TARGET_URL)
        if (!url.isNullOrBlank()) {
            pendingTargetUrl = url
            pendingTitle = sourceIntent.getStringExtra(JamesThewFirebaseMessagingService.EXTRA_TITLE)
        }
    }

    private fun requestNotificationPermissionIfNeeded() {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU) {
            val status = ContextCompat.checkSelfPermission(this, Manifest.permission.POST_NOTIFICATIONS)
            if (status == PackageManager.PERMISSION_GRANTED) {
                lifecycleScope.launch {
                    pushTokenRepository.syncCurrentDeviceToken()
                }
            } else {
                notificationPermissionLauncher.launch(Manifest.permission.POST_NOTIFICATIONS)
            }
        } else {
            lifecycleScope.launch {
                pushTokenRepository.syncCurrentDeviceToken()
            }
        }
    }
}

