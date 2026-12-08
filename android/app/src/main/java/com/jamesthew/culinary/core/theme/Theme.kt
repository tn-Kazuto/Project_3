package com.jamesthew.culinary.core.theme

import android.app.Activity
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.lightColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.runtime.SideEffect
import androidx.compose.ui.graphics.toArgb
import androidx.compose.ui.platform.LocalView
import androidx.core.view.WindowCompat

private val LuxuryLightColorScheme = lightColorScheme(
    primary = LuxuryCharcoal,
    onPrimary = LuxuryTextOnDark,
    primaryContainer = LuxuryGoldSoftBg,
    onPrimaryContainer = LuxuryCharcoal,
    secondary = LuxuryGold,
    onSecondary = LuxuryCharcoal,
    secondaryContainer = LuxuryCanvasSecondary,
    onSecondaryContainer = LuxuryInkPrimary,
    background = LuxuryAlabaster,
    onBackground = LuxuryInkPrimary,
    surface = LuxuryCardWhite,
    onSurface = LuxuryInkPrimary,
    surfaceVariant = LuxuryCanvasSecondary,
    onSurfaceVariant = LuxuryInkSecondary,
    outline = LuxuryBorderLight,
    error = LuxuryError,
    onError = LuxuryCardWhite
)

@Composable
fun JamesThewTheme(
    content: @Composable () -> Unit
) {
    val colorScheme = LuxuryLightColorScheme
    val view = LocalView.current

    if (!view.isInEditMode) {
        SideEffect {
            val window = (view.context as? Activity)?.window
            if (window != null) {
                window.statusBarColor = LuxuryCharcoal.toArgb()
                window.navigationBarColor = LuxuryCardWhite.toArgb()
                val controller = WindowCompat.getInsetsController(window, view)
                controller.isAppearanceLightStatusBars = false
                controller.isAppearanceLightNavigationBars = true
            }
        }
    }

    MaterialTheme(
        colorScheme = colorScheme,
        typography = Typography,
        content = content
    )
}
