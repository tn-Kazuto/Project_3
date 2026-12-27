package com.jamesthew.culinary.presentation.recipe.video

import com.jamesthew.culinary.core.network.resolveMediaUrl
import java.net.URI
import java.net.URISyntaxException

/** Playable form of a recipe `videoUrl`; mirrors the web client's `getVideoEmbed` rules. */
sealed interface RecipeVideoSource {
    /** YouTube / Vimeo player page rendered inside a WebView iframe. */
    data class Embed(val embedUrl: String) : RecipeVideoSource

    /** Direct HTTPS video file played natively. */
    data class Direct(val url: String) : RecipeVideoSource
}

private val YOUTUBE_ID = Regex("^[A-Za-z0-9_-]{11}$")
private val YOUTUBE_PATH_ID = Regex("^/(?:embed/|shorts/|live/|v/)?([A-Za-z0-9_-]{11})", RegexOption.IGNORE_CASE)
private val DIRECT_VIDEO_EXTENSIONS = setOf("mp4", "webm", "ogg", "mov")
private val LOCAL_HTTP_HOSTS = setOf("10.0.2.2", "localhost", "127.0.0.1")
private const val LOCAL_MEDIA_ORIGIN = "http://10.0.2.2:8000"

fun parseRecipeVideo(raw: String?): RecipeVideoSource? {
    val value = raw?.trim().orEmpty()
    if (value.isEmpty()) return null

    val normalizedValue = if (value.startsWith("/uploads/", ignoreCase = true) ||
        value.startsWith("/api/upload/", ignoreCase = true)
    ) {
        resolveMediaUrl(value) ?: "$LOCAL_MEDIA_ORIGIN$value"
    } else {
        value
    }

    val uri = try {
        URI(normalizedValue)
    } catch (_: URISyntaxException) {
        return null
    }
    val host = uri.host?.lowercase()?.removePrefix("www.") ?: return null
    val isHttps = uri.scheme.equals("https", ignoreCase = true)
    val isAllowedLocalHttp = uri.scheme.equals("http", ignoreCase = true) && host in LOCAL_HTTP_HOSTS
    if (!isHttps && !isAllowedLocalHttp) return null

    val path = uri.path.orEmpty()

    return when (host) {
        "youtu.be", "youtube.com", "m.youtube.com" -> {
            val videoId = if (host == "youtu.be") {
                path.removePrefix("/").substringBefore('/')
            } else {
                queryParam(uri.rawQuery, "v") ?: YOUTUBE_PATH_ID.find(path)?.groupValues?.get(1)
            }
            videoId?.takeIf { YOUTUBE_ID.matches(it) }
                ?.let { RecipeVideoSource.Embed("https://www.youtube.com/embed/$it") }
        }

        "vimeo.com", "player.vimeo.com" -> {
            Regex("\\d+").findAll(path).lastOrNull()?.value
                ?.let { RecipeVideoSource.Embed("https://player.vimeo.com/video/$it") }
        }

        else -> {
            val extension = path.substringAfterLast('.', missingDelimiterValue = "").lowercase()
            if (extension in DIRECT_VIDEO_EXTENSIONS) RecipeVideoSource.Direct(uri.toString()) else null
        }
    }
}

private fun queryParam(rawQuery: String?, name: String): String? =
    rawQuery?.split('&')
        ?.map { it.split('=', limit = 2) }
        ?.firstOrNull { it.firstOrNull() == name }
        ?.getOrNull(1)
        ?.takeIf { it.isNotBlank() }
