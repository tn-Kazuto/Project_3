package com.jamesthew.culinary.presentation.recipe.video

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

fun parseRecipeVideo(raw: String?): RecipeVideoSource? {
    val value = raw?.trim().orEmpty()
    if (value.isEmpty()) return null

    val uri = try {
        URI(value)
    } catch (_: URISyntaxException) {
        return null
    }
    if (!uri.scheme.equals("https", ignoreCase = true)) return null

    val host = uri.host?.lowercase()?.removePrefix("www.") ?: return null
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
