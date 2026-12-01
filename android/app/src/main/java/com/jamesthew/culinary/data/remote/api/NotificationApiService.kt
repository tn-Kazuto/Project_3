package com.jamesthew.culinary.data.remote.api

import com.jamesthew.culinary.data.remote.model.ApiResponse
import com.jamesthew.culinary.data.remote.model.RegisterDeviceTokenRequest
import retrofit2.Response
import retrofit2.http.Body
import retrofit2.http.DELETE
import retrofit2.http.POST
import retrofit2.http.Query

interface NotificationApiService {
    @POST("notifications/device-tokens")
    suspend fun registerDeviceToken(@Body request: RegisterDeviceTokenRequest): Response<ApiResponse<Boolean>>

    @DELETE("notifications/device-tokens")
    suspend fun unregisterDeviceToken(@Query("token") token: String): Response<ApiResponse<Boolean>>
}

