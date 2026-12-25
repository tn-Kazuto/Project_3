package com.jamesthew.culinary.data.remote.model

import com.google.gson.annotations.SerializedName

data class LoginRequest(
    @SerializedName("emailOrUsername") val emailOrUsername: String,
    @SerializedName("password") val password: String
)

data class RegisterRequest(
    @SerializedName("username") val username: String,
    @SerializedName("fullName") val fullName: String,
    @SerializedName("email") val email: String,
    @SerializedName("phone") val phone: String? = null,
    @SerializedName("password") val password: String,
    @SerializedName("confirmPassword") val confirmPassword: String,
    @SerializedName("planType") val planType: String, // MONTHLY or YEARLY
    @SerializedName("cardHolderName") val cardHolderName: String,
    @SerializedName("cardNumber") val cardNumber: String,
    @SerializedName("expiryDate") val expiryDate: String,
    @SerializedName("cvv") val cvv: String
)

data class UpdateProfileRequest(
    @SerializedName("fullName") val fullName: String,
    @SerializedName("phone") val phone: String? = null
)

data class ChangePasswordRequest(
    @SerializedName("currentPassword") val currentPassword: String,
    @SerializedName("newPassword") val newPassword: String
)

data class RenewSubscriptionRequest(
    @SerializedName("planType") val planType: String, // MONTHLY or YEARLY
    @SerializedName("cardHolderName") val cardHolderName: String,
    @SerializedName("cardNumber") val cardNumber: String,
    @SerializedName("expiryDate") val expiryDate: String,
    @SerializedName("cvv") val cvv: String
)

data class AuthResponseDto(
    @SerializedName("token") val token: String,
    @SerializedName("expiresAt") val expiresAt: String,
    @SerializedName("refreshToken") val refreshToken: String? = null,
    @SerializedName("user") val user: UserDto
)

data class RefreshTokenRequest(
    @SerializedName("refreshToken") val refreshToken: String
)

data class RevokeTokenRequest(
    @SerializedName("refreshToken") val refreshToken: String
)

data class UserDto(
    @SerializedName("userId") val userId: Int,
    @SerializedName("username") val username: String,
    @SerializedName("fullName") val fullName: String,
    @SerializedName("email") val email: String,
    @SerializedName("phone") val phone: String?,
    @SerializedName("role") val role: String,
    @SerializedName("subscriptionPlan") val subscriptionPlan: String?,
    @SerializedName("subscriptionAmount") val subscriptionAmount: Double?,
    @SerializedName("subscriptionStart") val subscriptionStart: String? = null,
    @SerializedName("subscriptionEnd") val subscriptionEnd: String? = null,
    @SerializedName("isSubscriptionActive") val isSubscriptionActive: Boolean
)

data class RevenueStatsDto(
    @SerializedName("totalUsers") val totalUsers: Int = 0,
    @SerializedName("activeSubscribers") val activeSubscribers: Int = 0,
    @SerializedName("totalRevenue") val totalRevenue: Double = 0.0,
    @SerializedName("monthlySubscribers") val monthlySubscribers: Int = 0,
    @SerializedName("yearlySubscribers") val yearlySubscribers: Int = 0
)
