package com.jamesthew.culinary.core.datastore

import android.content.Context
import androidx.datastore.preferences.core.edit
import androidx.datastore.preferences.core.stringPreferencesKey
import androidx.datastore.preferences.preferencesDataStore
import dagger.hilt.android.qualifiers.ApplicationContext
import kotlinx.coroutines.flow.Flow
import kotlinx.coroutines.flow.firstOrNull
import kotlinx.coroutines.flow.map
import javax.inject.Inject
import javax.inject.Singleton

private val Context.dataStore by preferencesDataStore(name = "jamesthew_prefs")

@Singleton
class TokenManager @Inject constructor(
    @ApplicationContext private val context: Context
) {
    companion object {
        private val KEY_TOKEN = stringPreferencesKey("jwt_token")
        private val KEY_REFRESH_TOKEN = stringPreferencesKey("refresh_token")
        private val KEY_ROLE = stringPreferencesKey("user_role")
        private val KEY_USERNAME = stringPreferencesKey("username")
        private val KEY_FCM_TOKEN = stringPreferencesKey("fcm_token")
        private val KEY_LANGUAGE = stringPreferencesKey("app_language")
        const val LANG_EN = "en"
        const val LANG_VI = "vi"
    }

    val languageFlow: Flow<String> = context.dataStore.data.map { prefs ->
        prefs[KEY_LANGUAGE] ?: LANG_EN
    }

    suspend fun saveLanguage(languageCode: String) {
        val normalized = if (languageCode == LANG_VI) LANG_VI else LANG_EN
        context.dataStore.edit { prefs ->
            prefs[KEY_LANGUAGE] = normalized
        }
    }

    val tokenFlow: Flow<String?> = context.dataStore.data.map { prefs ->
        prefs[KEY_TOKEN]
    }

    val roleFlow: Flow<String?> = context.dataStore.data.map { prefs ->
        prefs[KEY_ROLE]
    }

    suspend fun saveAuth(token: String, role: String, username: String, refreshToken: String? = null) {
        context.dataStore.edit { prefs ->
            prefs[KEY_TOKEN] = token
            prefs[KEY_ROLE] = role
            prefs[KEY_USERNAME] = username
            if (!refreshToken.isNullOrBlank()) {
                prefs[KEY_REFRESH_TOKEN] = refreshToken
            } else {
                prefs.remove(KEY_REFRESH_TOKEN)
            }
        }
    }

    suspend fun getToken(): String? {
        return tokenFlow.firstOrNull()
    }

    suspend fun getRefreshToken(): String? {
        return context.dataStore.data.map { prefs -> prefs[KEY_REFRESH_TOKEN] }.firstOrNull()
    }

    suspend fun updateTokens(token: String, refreshToken: String?) {
        context.dataStore.edit { prefs ->
            prefs[KEY_TOKEN] = token
            if (!refreshToken.isNullOrBlank()) {
                prefs[KEY_REFRESH_TOKEN] = refreshToken
            }
        }
    }

    suspend fun saveFcmToken(fcmToken: String) {
        context.dataStore.edit { prefs ->
            prefs[KEY_FCM_TOKEN] = fcmToken
        }
    }

    suspend fun getFcmToken(): String? {
        return context.dataStore.data.map { prefs -> prefs[KEY_FCM_TOKEN] }.firstOrNull()
    }

    suspend fun clearFcmToken() {
        context.dataStore.edit { prefs ->
            prefs.remove(KEY_FCM_TOKEN)
        }
    }

    suspend fun clearAuth() {
        context.dataStore.edit { prefs ->
            prefs.remove(KEY_TOKEN)
            prefs.remove(KEY_REFRESH_TOKEN)
            prefs.remove(KEY_ROLE)
            prefs.remove(KEY_USERNAME)
        }
    }
}

