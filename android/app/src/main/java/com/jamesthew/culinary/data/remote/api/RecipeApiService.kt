package com.jamesthew.culinary.data.remote.api

import com.jamesthew.culinary.data.remote.model.*
import okhttp3.MultipartBody
import okhttp3.RequestBody
import retrofit2.Response
import retrofit2.http.*

interface RecipeApiService {
    // Recipes
    @GET("recipes")
    suspend fun getRecipes(
        @Query("search") search: String? = null,
        @Query("categoryId") categoryId: Int? = null,
        @Query("isFreeOnly") isFreeOnly: Boolean? = null,
        @Query("includePreviews") includePreviews: Boolean = true
    ): Response<ApiResponse<List<RecipeDto>>>

    @GET("recipes/paged")
    suspend fun getRecipesPaged(
        @Query("page") page: Int = 1,
        @Query("pageSize") pageSize: Int = 6,
        @Query("search") search: String? = null,
        @Query("categoryId") categoryId: Int? = null,
        @Query("isFreeOnly") isFreeOnly: Boolean? = null,
        @Query("includePreviews") includePreviews: Boolean = true
    ): Response<ApiResponse<PagedResultDto<RecipeDto>>>

    @GET("recipes/{id}")
    suspend fun getRecipeById(@Path("id") id: Int): Response<ApiResponse<RecipeDto>>

    @GET("recipes/my-recipes")
    suspend fun getMyRecipes(): Response<ApiResponse<List<RecipeDto>>>

    @POST("recipes")
    suspend fun createRecipe(@Body request: CreateRecipeRequest): Response<ApiResponse<RecipeDto>>

    @PUT("recipes/{id}")
    suspend fun updateRecipe(
        @Path("id") id: Int,
        @Body request: UpdateRecipeRequest
    ): Response<ApiResponse<RecipeDto>>

    @DELETE("recipes/{id}")
    suspend fun deleteRecipe(@Path("id") id: Int): Response<ApiResponse<Boolean>>

    @Multipart
    @POST("upload")
    suspend fun uploadImage(
        @Part file: MultipartBody.Part,
        @Part("folder") folder: RequestBody
    ): Response<ApiResponse<FileUploadResponseDto>>

    @Multipart
    @POST("upload/contest-media")
    suspend fun uploadMediaVideo(
        @Part file: MultipartBody.Part
    ): Response<ApiResponse<FileUploadResponseDto>>

    @POST("recipes/{id}/share")
    suspend fun shareRecipe(
        @Path("id") id: Int,
        @Body request: ShareRecipeRequest = ShareRecipeRequest()
    ): Response<ApiResponse<Any>>

    // Categories
    @GET("categories")
    suspend fun getCategories(): Response<ApiResponse<List<CategoryDto>>>

    // Tips
    @GET("tips")
    suspend fun getTips(
        @Query("search") search: String? = null,
        @Query("includePreviews") includePreviews: Boolean = true
    ): Response<ApiResponse<List<TipDto>>>

    @GET("tips/paged")
    suspend fun getTipsPaged(
        @Query("page") page: Int = 1,
        @Query("pageSize") pageSize: Int = 4,
        @Query("search") search: String? = null,
        @Query("includePreviews") includePreviews: Boolean = true
    ): Response<ApiResponse<PagedResultDto<TipDto>>>

    @GET("tips/my-tips")
    suspend fun getMyTips(): Response<ApiResponse<List<TipDto>>>

    @POST("tips")
    suspend fun createTip(@Body request: CreateTipRequest): Response<ApiResponse<TipDto>>

    @PUT("tips/{id}")
    suspend fun updateTip(
        @Path("id") id: Int,
        @Body request: UpdateTipRequest
    ): Response<ApiResponse<TipDto>>

    @DELETE("tips/{id}")
    suspend fun deleteTip(@Path("id") id: Int): Response<ApiResponse<Boolean>>

    // Contests & Community Voting
    @GET("contests")
    suspend fun getContests(): Response<ApiResponse<List<ContestDto>>>

    @POST("contests/{id}/entries")
    suspend fun submitContestEntry(
        @Path("id") contestId: Int,
        @Body request: SubmitContestEntryRequest
    ): Response<ApiResponse<Any>>

    @GET("contests/{id}/community-entries")
    suspend fun getCommunityEntries(
        @Path("id") contestId: Int,
        @Query("orderByVotes") orderByVotes: Boolean = true
    ): Response<ApiResponse<List<ContestEntryDto>>>

    @POST("contests/entries/{entryId}/vote")
    suspend fun voteContestEntry(
        @Path("entryId") entryId: Int,
        @Body request: VoteEntryRequest = VoteEntryRequest()
    ): Response<ApiResponse<VoteEntryResponseDto>>

    @DELETE("contests/entries/{entryId}/vote")
    suspend fun unvoteContestEntry(
        @Path("entryId") entryId: Int,
        @Query("guestEmail") guestEmail: String? = null
    ): Response<ApiResponse<VoteEntryResponseDto>>

    // Announcements
    @GET("announcements")
    suspend fun getAnnouncements(): Response<ApiResponse<List<AnnouncementDto>>>

    // Feedbacks & FAQs
    @GET("feedbacks/recipe/{recipeId}")
    suspend fun getRecipeFeedbacks(@Path("recipeId") recipeId: Int): Response<ApiResponse<List<FeedbackDto>>>

    @POST("feedbacks")
    suspend fun createFeedback(@Body request: CreateFeedbackRequest): Response<ApiResponse<FeedbackDto>>

    @GET("faqs")
    suspend fun getFaqs(): Response<ApiResponse<List<FaqDto>>>

    // Notifications & Profile
    @GET("notifications/summary")
    suspend fun getNotificationsSummary(): Response<ApiResponse<NotificationSummaryDto>>

    @PUT("notifications/{id}/read")
    suspend fun markNotificationRead(@Path("id") id: Int): Response<ApiResponse<Boolean>>

    @PUT("notifications/read-all")
    suspend fun markAllNotificationsRead(): Response<ApiResponse<Int>>

    @GET("users/profile")
    suspend fun getUserProfile(): Response<ApiResponse<UserDto>>
}
