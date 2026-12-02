package com.jamesthew.culinary.data.repository

import android.content.Context
import com.google.firebase.FirebaseApp
import com.google.firebase.messaging.FirebaseMessaging
import com.jamesthew.culinary.core.datastore.TokenManager
import com.jamesthew.culinary.data.remote.api.NotificationApiService
import com.jamesthew.culinary.data.remote.model.RegisterDeviceTokenRequest
import dagger.hilt.android.qualifiers.ApplicationContext
import kotlinx.coroutines.suspendCancellableCoroutine
import javax.inject.Inject
import javax.inject.Singleton
import kotlin.coroutines.resume

@Singleton
class PushTokenRepository @Inject constructor(
    @ApplicationContext private val context: Context,
    private val notificationApi: NotificationApiService,
    private val tokenManager: TokenManager
) {
    /** Fetches the active FCM registration token if Firebase is configured and binds it to the signed-in user. */
    suspend fun syncCurrentDeviceToken() {
        val jwt = tokenManager.getToken()
        if (jwt.isNullOrBlank() || FirebaseApp.getApps(context).isEmpty()) {
            return
        }

        val fcmToken = fetchFcmTokenOrNull() ?: return
        registerDeviceToken(fcmToken)
    }

    /** Persists the FCM token locally and registers it on the notification microservice when logged in. */
    suspend fun registerDeviceToken(fcmToken: String) {
        if (fcmToken.isBlank()) return
        tokenManager.saveFcmToken(fcmToken)

        val jwt = tokenManager.getToken()
        if (jwt.isNullOrBlank()) return

        try {
            notificationApi.registerDeviceToken(
                RegisterDeviceTokenRequest(token = fcmToken, platform = "ANDROID")
            )
        } catch (_: Exception) {
            // Non-blocking: token remains persisted locally to retry on next login/refresh.
        }
    }

    /** Unbinds the active FCM token before local JWT credentials are cleared on logout. */
    suspend fun unregisterCurrentDeviceToken() {
        val fcmToken = tokenManager.getFcmToken() ?: return
        tokenManager.clearFcmToken()

        val jwt = tokenManager.getToken()
        if (jwt.isNullOrBlank()) return

        try {
            notificationApi.unregisterDeviceToken(fcmToken)
        } catch (_: Exception) {
            // Best-effort cleanup; expired tokens are also removed server-side on delivery failure.
        }
    }

    private suspend fun fetchFcmTokenOrNull(): String? = suspendCancellableCoroutine { continuation ->
        try {
            FirebaseMessaging.getInstance().token
                .addOnSuccessListener { token ->
                    if (continuation.isActive) continuation.resume(token)
                }
                .addOnFailureListener {
                    if (continuation.isActive) continuation.resume(null)
                }
        } catch (_: Exception) {
            if (continuation.isActive) continuation.resume(null)
        }
    }
}

