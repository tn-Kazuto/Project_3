package com.jamesthew.culinary.data.remote.model

data class RegisterDeviceTokenRequest(
    val token: String,
    val platform: String = "ANDROID"
)

