package com.jamesthew.culinary.core.network

import com.google.gson.Gson
import com.google.gson.reflect.TypeToken
import com.jamesthew.culinary.BuildConfig
import com.jamesthew.culinary.core.datastore.TokenManager
import com.jamesthew.culinary.data.remote.model.ApiResponse
import com.jamesthew.culinary.data.remote.model.AuthResponseDto
import com.jamesthew.culinary.data.remote.model.RefreshTokenRequest
import kotlinx.coroutines.runBlocking
import okhttp3.Authenticator
import okhttp3.MediaType.Companion.toMediaType
import okhttp3.OkHttpClient
import okhttp3.Request
import okhttp3.RequestBody.Companion.toRequestBody
import okhttp3.Response
import okhttp3.Route
import java.util.concurrent.TimeUnit
import javax.inject.Inject
import javax.inject.Singleton

@Singleton
class TokenAuthenticator @Inject constructor(
    private val tokenManager: TokenManager
) : Authenticator {

    private val lock = Any()
    private val gson = Gson()
    private val jsonMediaType = "application/json; charset=utf-8".toMediaType()
    private val refreshClient: OkHttpClient = OkHttpClient.Builder()
        .connectTimeout(15, TimeUnit.SECONDS)
        .readTimeout(15, TimeUnit.SECONDS)
        .writeTimeout(15, TimeUnit.SECONDS)
        .build()

    override fun authenticate(route: Route?, response: Response): Request? {
        val requestPath = response.request.url.encodedPath
        if (requestPath.contains("/auth/login") ||
            requestPath.contains("/auth/register") ||
            requestPath.contains("/auth/refresh-token") ||
            requestPath.contains("/auth/logout") ||
            responseCount(response) >= 2
        ) {
            return null
        }

        synchronized(lock) {
            val requestAuthHeader = response.request.header("Authorization")
            val currentToken = runBlocking { tokenManager.getToken() }
            if (!currentToken.isNullOrBlank() && requestAuthHeader != "Bearer $currentToken") {
                return response.request.newBuilder()
                    .header("Authorization", "Bearer $currentToken")
                    .build()
            }

            val refreshToken = runBlocking { tokenManager.getRefreshToken() }
            if (refreshToken.isNullOrBlank()) {
                runBlocking { tokenManager.clearAuth() }
                return null
            }

            return try {
                val payload = gson.toJson(RefreshTokenRequest(refreshToken))
                val refreshUrl = "${BuildConfig.API_BASE_URL.trimEnd('/')}/auth/refresh-token"
                val refreshRequest = Request.Builder()
                    .url(refreshUrl)
                    .header("Content-Type", "application/json")
                    .header("Accept", "application/json")
                    .header("X-Client-Type", "mobile")
                    .post(payload.toRequestBody(jsonMediaType))
                    .build()

                refreshClient.newCall(refreshRequest).execute().use { refreshResponse ->
                    if (!refreshResponse.isSuccessful) {
                        runBlocking { tokenManager.clearAuth() }
                        return null
                    }

                    val bodyString = refreshResponse.body?.string() ?: return null
                    val responseType = object : TypeToken<ApiResponse<AuthResponseDto>>() {}.type
                    val parsed: ApiResponse<AuthResponseDto>? = gson.fromJson(bodyString, responseType)
                    val authData = parsed?.data
                    if (parsed?.success != true || authData == null || authData.token.isBlank()) {
                        runBlocking { tokenManager.clearAuth() }
                        return null
                    }

                    runBlocking { tokenManager.updateTokens(authData.token, authData.refreshToken) }
                    response.request.newBuilder()
                        .header("Authorization", "Bearer ${authData.token}")
                        .build()
                }
            } catch (_: Exception) {
                null
            }
        }
    }

    private fun responseCount(response: Response): Int {
        var count = 1
        var prior = response.priorResponse
        while (prior != null) {
            count++
            prior = prior.priorResponse
        }
        return count
    }
}
