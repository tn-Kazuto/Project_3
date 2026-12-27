package com.jamesthew.culinary.core.network

import com.jamesthew.culinary.BuildConfig

/**
 * Resolves relative API media paths (e.g. "/api/upload/recipes/abc.jpg") against
 * the configured backend origin so Coil can load images uploaded from Web or Android.
 */
fun resolveMediaUrl(rawUrl: String?): String? {
    val trimmed = rawUrl?.trim()?.takeIf { it.isNotEmpty() } ?: return null
    if (trimmed.startsWith("http://", ignoreCase = true) ||
        trimmed.startsWith("https://", ignoreCase = true)
    ) {
        return trimmed
    }
    if (trimmed.startsWith("/")) {
        val base = BuildConfig.API_BASE_URL.trimEnd('/')
        val origin = if (base.endsWith("/api", ignoreCase = true)) {
            base.dropLast(4)
        } else {
            base
        }
        return "$origin$trimmed"
    }
    return trimmed
}
