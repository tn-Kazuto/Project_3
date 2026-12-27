package com.jamesthew.culinary.data.remote.model

import com.google.gson.annotations.SerializedName

data class PagedResultDto<T>(
    @SerializedName("items") val items: List<T> = emptyList(),
    @SerializedName("totalCount") val totalCount: Int = 0,
    @SerializedName("pageIndex") val pageIndex: Int = 1,
    @SerializedName("pageSize") val pageSize: Int = 6,
    @SerializedName("totalPages") val totalPages: Int = 1,
    @SerializedName("hasPreviousPage") val hasPreviousPage: Boolean = false,
    @SerializedName("hasNextPage") val hasNextPage: Boolean = false
)

data class RecipeDto(
    @SerializedName("recipeId") val recipeId: Int,
    @SerializedName("authorId") val authorId: Int,
    @SerializedName("authorName") val authorName: String,
    @SerializedName("categoryId") val categoryId: Int,
    @SerializedName("categoryName") val categoryName: String,
    @SerializedName("title") val title: String,
    @SerializedName("ingredients") val ingredients: String = "",
    @SerializedName("cookingProcedure") val cookingProcedure: String = "",
    @SerializedName("imageUrl") val imageUrl: String?,
    @SerializedName("thumbnailUrl") val thumbnailUrl: String? = null,
    @SerializedName("isFree") val isFree: Boolean,
    @SerializedName("contentType") val contentType: String = "ARTICLE",
    @SerializedName("videoUrl") val videoUrl: String?,
    @SerializedName("shareCount") val shareCount: Int = 0,
    @SerializedName("feedbackCount") val feedbackCount: Int = 0,
    @SerializedName("createdAt") val createdAt: String? = null,
    @SerializedName("updatedAt") val updatedAt: String? = null,
    @SerializedName("accessLevel") val accessLevel: String? = null,
    @SerializedName("isContentTruncated") val isContentTruncated: Boolean = false
) {
    val coverImageUrl: String?
        get() = imageUrl?.takeIf { it.isNotBlank() } ?: thumbnailUrl?.takeIf { it.isNotBlank() }

    /** Members-only recipe served as a partial preview; the server strips the video and half the steps. */
    val isLocked: Boolean
        get() = isContentTruncated || accessLevel.equals("PREVIEW", ignoreCase = true)

    val hasVideoContent: Boolean
        get() = !videoUrl.isNullOrBlank() || contentType.uppercase() in VIDEO_CONTENT_TYPES

    private companion object {
        val VIDEO_CONTENT_TYPES = setOf("VIDEO", "LIVESHOW", "TALKSHOW")
    }
}

data class CreateRecipeRequest(
    @SerializedName("categoryId") val categoryId: Int,
    @SerializedName("title") val title: String,
    @SerializedName("ingredients") val ingredients: String,
    @SerializedName("cookingProcedure") val cookingProcedure: String,
    @SerializedName("imageUrl") val imageUrl: String? = null,
    @SerializedName("thumbnailUrl") val thumbnailUrl: String? = null,
    @SerializedName("videoUrl") val videoUrl: String? = null,
    @SerializedName("contentType") val contentType: String = "ARTICLE",
    @SerializedName("isFree") val isFree: Boolean = false
)

data class UpdateRecipeRequest(
    @SerializedName("categoryId") val categoryId: Int,
    @SerializedName("title") val title: String,
    @SerializedName("ingredients") val ingredients: String,
    @SerializedName("cookingProcedure") val cookingProcedure: String,
    @SerializedName("imageUrl") val imageUrl: String? = null,
    @SerializedName("thumbnailUrl") val thumbnailUrl: String? = null,
    @SerializedName("videoUrl") val videoUrl: String? = null,
    @SerializedName("contentType") val contentType: String = "ARTICLE",
    @SerializedName("isFree") val isFree: Boolean = false
)

data class FileUploadResponseDto(
    @SerializedName("url") val url: String,
    @SerializedName("fileName") val fileName: String? = null
)

data class CategoryDto(
    @SerializedName("categoryId") val categoryId: Int,
    @SerializedName("categoryName") val categoryName: String,
    @SerializedName("description") val description: String?
)

data class TipDto(
    @SerializedName("tipId") val tipId: Int,
    @SerializedName("authorId") val authorId: Int = 0,
    @SerializedName("title") val title: String,
    @SerializedName("content") val content: String = "",
    @SerializedName("authorName") val authorName: String = "Chef James Thew",
    @SerializedName("categoryName") val categoryName: String? = null,
    @SerializedName("isFree") val isFree: Boolean = true,
    @SerializedName("videoUrl") val videoUrl: String? = null,
    @SerializedName("createdAt") val createdAt: String? = null,
    @SerializedName("updatedAt") val updatedAt: String? = null,
    @SerializedName("accessLevel") val accessLevel: String? = null,
    @SerializedName("isContentTruncated") val isContentTruncated: Boolean = false
) {
    val isLocked: Boolean
        get() = isContentTruncated || accessLevel.equals("PREVIEW", ignoreCase = true)
}

data class CreateTipRequest(
    @SerializedName("title") val title: String,
    @SerializedName("content") val content: String,
    @SerializedName("isFree") val isFree: Boolean = false,
    @SerializedName("videoUrl") val videoUrl: String? = null
)

data class UpdateTipRequest(
    @SerializedName("title") val title: String,
    @SerializedName("content") val content: String,
    @SerializedName("isFree") val isFree: Boolean = false,
    @SerializedName("videoUrl") val videoUrl: String? = null
)

data class ContestDto(
    @SerializedName("contestId") val contestId: Int,
    @SerializedName("title") val title: String,
    @SerializedName("description") val description: String = "",
    @SerializedName("contestType") val contestType: String = "RECIPE",
    @SerializedName("startDate") val startDate: String? = null,
    @SerializedName("endDate") val endDate: String? = null,
    @SerializedName("isActive") val isActive: Boolean = true,
    @SerializedName("creatorName") val creatorName: String? = null,
    @SerializedName("entryCount") val entryCount: Int = 0
)

data class SubmitContestEntryRequest(
    @SerializedName("title") val title: String,
    @SerializedName("ingredients") val ingredients: String? = null,
    @SerializedName("cookingProcedure") val cookingProcedure: String? = null,
    @SerializedName("tipContent") val tipContent: String? = null,
    @SerializedName("guestName") val guestName: String? = null,
    @SerializedName("guestEmail") val guestEmail: String? = null
)

data class ContestEntryDto(
    @SerializedName("entryId") val entryId: Int,
    @SerializedName("contestId") val contestId: Int = 0,
    @SerializedName("contestType") val contestType: String? = null,
    @SerializedName("title") val title: String,
    @SerializedName("submitterName") val submitterName: String? = null,
    @SerializedName("authorName") val authorName: String? = null,
    @SerializedName("guestName") val guestName: String? = null,
    @SerializedName("isGuest") val isGuest: Boolean = false,
    @SerializedName("ingredients") val ingredients: String? = null,
    @SerializedName("cookingProcedure") val cookingProcedure: String? = null,
    @SerializedName("tipContent") val tipContent: String? = null,
    @SerializedName("submittedAt") val submittedAt: String? = null,
    @SerializedName("voteCount") val voteCount: Int = 0,
    @SerializedName("hasUserVoted") val hasUserVoted: Boolean = false,
    @SerializedName("isWinner") val isWinner: Boolean = false
) {
    val displayAuthor: String
        get() = submitterName?.takeIf { it.isNotBlank() }
            ?: authorName?.takeIf { it.isNotBlank() }
            ?: guestName?.takeIf { it.isNotBlank() }
            ?: "Culinary Participant"
}

data class VoteEntryRequest(
    @SerializedName("guestEmail") val guestEmail: String? = null
)

data class VoteEntryResponseDto(
    @SerializedName("newVoteCount") val newVoteCount: Int = 0,
    @SerializedName("hasVoted") val hasVoted: Boolean = true,
    @SerializedName("message") val message: String? = null
)

data class AnnouncementDto(
    @SerializedName("announcementId") val announcementId: Int,
    @SerializedName("title") val title: String,
    @SerializedName("content") val content: String = "",
    @SerializedName("contestTitle") val contestTitle: String? = null,
    @SerializedName("winnerName") val winnerName: String? = null,
    @SerializedName("publishedAt") val publishedAt: String? = null
)

data class FeedbackDto(
    @SerializedName("feedbackId") val feedbackId: Int,
    @SerializedName("recipeId") val recipeId: Int? = null,
    @SerializedName("senderName") val senderName: String? = null,
    @SerializedName("senderEmail") val senderEmail: String? = null,
    @SerializedName("comment") val comment: String = "",
    @SerializedName("rating") val rating: Int? = null,
    @SerializedName("createdAt") val createdAt: String? = null
)

data class CreateFeedbackRequest(
    @SerializedName("recipeId") val recipeId: Int? = null,
    @SerializedName("senderName") val senderName: String? = null,
    @SerializedName("senderEmail") val senderEmail: String? = null,
    @SerializedName("comment") val comment: String,
    @SerializedName("rating") val rating: Int? = null
)

data class FaqDto(
    @SerializedName("faqId") val faqId: Int,
    @SerializedName("question") val question: String,
    @SerializedName("answer") val answer: String
)

data class ShareRecipeRequest(
    @SerializedName("channel") val channel: String = "android_app"
)

data class NotificationDto(
    @SerializedName("notificationId") val notificationId: Int,
    @SerializedName("title") val title: String,
    @SerializedName("message") val message: String,
    @SerializedName("targetUrl") val targetUrl: String? = null,
    @SerializedName("isRead") val isRead: Boolean = false,
    @SerializedName("createdAt") val createdAt: String? = null
)

data class NotificationSummaryDto(
    @SerializedName("unreadCount") val unreadCount: Int = 0,
    @SerializedName("recentNotifications") val recentNotifications: List<NotificationDto> = emptyList()
)
