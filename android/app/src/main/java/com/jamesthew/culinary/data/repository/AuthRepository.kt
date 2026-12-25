package com.jamesthew.culinary.data.repository

import com.google.gson.JsonParser
import com.jamesthew.culinary.core.datastore.TokenManager
import com.jamesthew.culinary.core.network.NetworkResult
import com.jamesthew.culinary.data.remote.api.AuthApiService
import com.jamesthew.culinary.data.remote.model.*
import kotlinx.coroutines.flow.Flow
import retrofit2.Response
import java.util.UUID
import javax.inject.Inject
import javax.inject.Singleton

@Singleton
class AuthRepository @Inject constructor(
    private val authApi: AuthApiService,
    private val tokenManager: TokenManager,
    private val pushTokenRepository: PushTokenRepository
) {
    val tokenFlow: Flow<String?> = tokenManager.tokenFlow
    val roleFlow: Flow<String?> = tokenManager.roleFlow

    suspend fun login(emailOrUsername: String, password: String): NetworkResult<AuthResponseDto> {
        return try {
            val response = authApi.login(LoginRequest(emailOrUsername, password))
            val body = response.body()
            if (response.isSuccessful && body != null && body.success && body.data != null) {
                val data = body.data
                tokenManager.saveAuth(
                    token = data.token,
                    role = data.user.role,
                    username = data.user.username,
                    refreshToken = data.refreshToken
                )
                pushTokenRepository.syncCurrentDeviceToken()
                NetworkResult.Success(data)
            } else {
                val errorMsg = extractAuthError(response, body?.message ?: body?.errors?.firstOrNull(), "Invalid credentials.")
                NetworkResult.Error(errorMsg, response.code())
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun register(request: RegisterRequest): NetworkResult<AuthResponseDto> {
        return try {
            val response = authApi.register(request)
            val body = response.body()
            if (response.isSuccessful && body != null && body.success && body.data != null) {
                val data = body.data
                tokenManager.saveAuth(
                    token = data.token,
                    role = data.user.role,
                    username = data.user.username,
                    refreshToken = data.refreshToken
                )
                pushTokenRepository.syncCurrentDeviceToken()
                NetworkResult.Success(data)
            } else {
                val errorMsg = extractAuthError(response, body?.message ?: body?.errors?.firstOrNull(), "Registration failed.")
                NetworkResult.Error(errorMsg, response.code())
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun logout() {
        val refreshToken = tokenManager.getRefreshToken()
        if (!refreshToken.isNullOrBlank()) {
            runCatching { authApi.logout(RevokeTokenRequest(refreshToken)) }
        }
        pushTokenRepository.unregisterCurrentDeviceToken()
        tokenManager.clearAuth()
    }

    suspend fun getCurrentUser(): NetworkResult<UserDto> {
        return try {
            val response = authApi.getCurrentUser()
            val body = response.body()
            if (response.isSuccessful && body != null && body.success && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to fetch user session.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun updateProfile(fullName: String, phone: String?): NetworkResult<UserDto> {
        return try {
            val response = authApi.updateProfile(UpdateProfileRequest(fullName, phone))
            val body = response.body()
            if (response.isSuccessful && body != null && body.success && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to update profile.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun changePassword(currentPassword: String, newPassword: String): NetworkResult<Boolean> {
        return try {
            val response = authApi.changePassword(ChangePasswordRequest(currentPassword, newPassword))
            val body = response.body()
            if (response.isSuccessful && body != null && body.success) {
                NetworkResult.Success(true)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to change password.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun renewSubscription(request: RenewSubscriptionRequest): NetworkResult<UserDto> {
        return try {
            val idempotencyKey = UUID.randomUUID().toString()
            val response = authApi.renewSubscription(idempotencyKey, request)
            val body = response.body()
            if (response.isSuccessful && body != null && body.success && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Subscription renewal failed.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getAdminRevenue(): NetworkResult<RevenueStatsDto> {
        return try {
            val response = authApi.getAdminRevenue()
            val body = response.body()
            if (response.isSuccessful && body != null && body.success && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(extractAuthError(response, body?.message, "Unable to load revenue stats."))
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    private fun extractAuthError(response: Response<*>, bodyMessage: String?, fallback: String): String {
        if (!bodyMessage.isNullOrBlank()) return bodyMessage
        return try {
            val raw = response.errorBody()?.string()?.takeIf { it.isNotBlank() } ?: return fallback
            val json = JsonParser.parseString(raw).asJsonObject
            val message = json.get("message")?.takeIf { !it.isJsonNull }?.asString?.takeIf { it.isNotBlank() }
            if (message != null) return message

            val errorsEl = json.get("errors")
            if (errorsEl != null && errorsEl.isJsonObject) {
                val firstField = errorsEl.asJsonObject.entrySet().firstOrNull()?.value
                if (firstField != null && firstField.isJsonArray && firstField.asJsonArray.size() > 0) {
                    return firstField.asJsonArray[0].asString
                }
            } else if (errorsEl != null && errorsEl.isJsonArray && errorsEl.asJsonArray.size() > 0) {
                return errorsEl.asJsonArray[0].asString
            }

            json.get("title")?.takeIf { !it.isJsonNull }?.asString?.takeIf { it.isNotBlank() } ?: fallback
        } catch (_: Exception) {
            fallback
        }
    }
}
