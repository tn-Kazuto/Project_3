package com.jamesthew.culinary.data.remote.api

import com.jamesthew.culinary.data.remote.model.*
import retrofit2.Response
import retrofit2.http.*

interface AuthApiService {
    @POST("auth/login")
    suspend fun login(@Body request: LoginRequest): Response<ApiResponse<AuthResponseDto>>

    @POST("auth/register")
    suspend fun register(@Body request: RegisterRequest): Response<ApiResponse<AuthResponseDto>>

    @POST("auth/refresh-token")
    suspend fun refreshToken(@Body request: RefreshTokenRequest): Response<ApiResponse<AuthResponseDto>>

    @POST("auth/logout")
    suspend fun logout(@Body request: RevokeTokenRequest): Response<ApiResponse<Boolean>>

    @GET("auth/me")
    suspend fun getCurrentUser(): Response<ApiResponse<UserDto>>

    @PUT("users/profile")
    suspend fun updateProfile(@Body request: UpdateProfileRequest): Response<ApiResponse<UserDto>>

    @POST("users/change-password")
    suspend fun changePassword(@Body request: ChangePasswordRequest): Response<ApiResponse<Boolean>>

    @POST("users/subscription/renew")
    suspend fun renewSubscription(
        @Header("Idempotency-Key") idempotencyKey: String,
        @Body request: RenewSubscriptionRequest
    ): Response<ApiResponse<UserDto>>

    @GET("users/admin/revenue")
    suspend fun getAdminRevenue(): Response<ApiResponse<RevenueStatsDto>>
}
