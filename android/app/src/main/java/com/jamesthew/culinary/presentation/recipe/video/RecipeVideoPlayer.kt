package com.jamesthew.culinary.presentation.recipe.video

import android.annotation.SuppressLint
import android.net.Uri
import android.view.ViewGroup
import android.webkit.WebChromeClient
import android.webkit.WebView
import android.webkit.WebViewClient
import android.widget.MediaController
import android.widget.VideoView
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.material3.CircularProgressIndicator
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.viewinterop.AndroidView
import com.jamesthew.culinary.core.theme.LuxuryGoldLight

// YouTube rejects embeds that arrive without a referrer, so the iframe is hosted under an HTTPS origin.
private const val EMBED_BASE_URL = "https://app.jamesthew.culinary/"

/** Plays a recipe video inline. Callers must render this only after the user asked to play. */
@Composable
fun RecipeVideoPlayer(
    source: RecipeVideoSource,
    modifier: Modifier = Modifier
) {
    Box(modifier = modifier.background(Color.Black)) {
        when (source) {
            is RecipeVideoSource.Embed -> EmbeddedVideo(source.embedUrl)
            is RecipeVideoSource.Direct -> DirectVideo(source.url)
        }
    }
}

@SuppressLint("SetJavaScriptEnabled")
@Composable
private fun EmbeddedVideo(embedUrl: String) {
    AndroidView(
        modifier = Modifier.fillMaxSize(),
        factory = { context ->
            WebView(context).apply {
                layoutParams = ViewGroup.LayoutParams(
                    ViewGroup.LayoutParams.MATCH_PARENT,
                    ViewGroup.LayoutParams.MATCH_PARENT
                )
                setBackgroundColor(android.graphics.Color.BLACK)
                settings.javaScriptEnabled = true
                settings.domStorageEnabled = true
                settings.mediaPlaybackRequiresUserGesture = false
                settings.loadWithOverviewMode = true
                settings.useWideViewPort = true
                webViewClient = WebViewClient()
                webChromeClient = WebChromeClient()
                loadDataWithBaseURL(EMBED_BASE_URL, buildEmbedHtml(embedUrl), "text/html", "utf-8", null)
            }
        },
        onRelease = { webView ->
            webView.stopLoading()
            webView.destroy()
        }
    )
}

@Composable
private fun DirectVideo(url: String) {
    var isPreparing by remember(url) { mutableStateOf(true) }
    Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
        AndroidView(
            modifier = Modifier.fillMaxSize(),
            factory = { context ->
                VideoView(context).apply {
                    val controller = MediaController(context).also { it.setAnchorView(this) }
                    setMediaController(controller)
                    setOnPreparedListener {
                        isPreparing = false
                        start()
                    }
                    setOnErrorListener { _, _, _ ->
                        isPreparing = false
                        false
                    }
                    setVideoURI(Uri.parse(url))
                }
            },
            onRelease = { videoView -> videoView.stopPlayback() }
        )
        if (isPreparing) CircularProgressIndicator(color = LuxuryGoldLight)
    }
}

private fun buildEmbedHtml(embedUrl: String): String {
    val src = "$embedUrl?autoplay=1&playsinline=1&rel=0"
    return """
        <!DOCTYPE html>
        <html><head><meta name="viewport" content="width=device-width, initial-scale=1">
        <style>html,body{margin:0;padding:0;height:100%;background:#000;overflow:hidden}
        iframe{position:absolute;inset:0;width:100%;height:100%;border:0}</style></head>
        <body><iframe src="$src" referrerpolicy="strict-origin-when-cross-origin"
        allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"></iframe>
        </body></html>
    """.trimIndent()
}
