package com.jamesthew.culinary.data.repository

import com.google.gson.JsonParser
import com.jamesthew.culinary.core.network.NetworkResult
import com.jamesthew.culinary.data.remote.api.RecipeApiService
import com.jamesthew.culinary.data.remote.model.*
import retrofit2.Response
import javax.inject.Inject
import javax.inject.Singleton

@Singleton
class RecipeRepository @Inject constructor(
    private val recipeApi: RecipeApiService
) {
    suspend fun getRecipes(
        search: String? = null,
        categoryId: Int? = null,
        isFreeOnly: Boolean? = null
    ): NetworkResult<List<RecipeDto>> {
        return try {
            val response = recipeApi.getRecipes(search, categoryId, isFreeOnly)
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to load recipes.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getRecipesPaged(
        page: Int = 1,
        pageSize: Int = 6,
        search: String? = null,
        categoryId: Int? = null,
        isFreeOnly: Boolean? = null
    ): NetworkResult<PagedResultDto<RecipeDto>> {
        return try {
            val response = recipeApi.getRecipesPaged(page, pageSize, search, categoryId, isFreeOnly)
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(extractErrorMessage(response, body?.message, "Unable to load recipes."))
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getRecipeById(id: Int): NetworkResult<RecipeDto> {
        return try {
            val response = recipeApi.getRecipeById(id)
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Recipe not found.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getMyRecipes(): NetworkResult<List<RecipeDto>> {
        return try {
            val response = recipeApi.getMyRecipes()
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to load your recipes.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun createRecipe(request: CreateRecipeRequest): NetworkResult<RecipeDto> {
        return try {
            val response = recipeApi.createRecipe(request)
            val body = response.body()
            if (response.isSuccessful && body != null && body.success && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to publish recipe.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun deleteRecipe(id: Int): Boolean {
        return try {
            recipeApi.deleteRecipe(id).isSuccessful
        } catch (_: Exception) {
            false
        }
    }

    suspend fun shareRecipe(id: Int): Boolean {
        return try {
            recipeApi.shareRecipe(id).isSuccessful
        } catch (_: Exception) {
            false
        }
    }

    suspend fun getCategories(): NetworkResult<List<CategoryDto>> {
        return try {
            val response = recipeApi.getCategories()
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to load categories.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getTips(search: String? = null): NetworkResult<List<TipDto>> {
        return try {
            val response = recipeApi.getTips(search)
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to load culinary tips.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getTipsPaged(
        page: Int = 1,
        pageSize: Int = 4,
        search: String? = null
    ): NetworkResult<PagedResultDto<TipDto>> {
        return try {
            val response = recipeApi.getTipsPaged(page, pageSize, search)
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(extractErrorMessage(response, body?.message, "Unable to load culinary tips."))
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getMyTips(): NetworkResult<List<TipDto>> {
        return try {
            val response = recipeApi.getMyTips()
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to load your tips.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun createTip(request: CreateTipRequest): NetworkResult<TipDto> {
        return try {
            val response = recipeApi.createTip(request)
            val body = response.body()
            if (response.isSuccessful && body != null && body.success && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to publish tip.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun deleteTip(id: Int): Boolean {
        return try {
            recipeApi.deleteTip(id).isSuccessful
        } catch (_: Exception) {
            false
        }
    }

    suspend fun getContests(): NetworkResult<List<ContestDto>> {
        return try {
            val response = recipeApi.getContests()
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to load contests.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun submitContestEntry(contestId: Int, request: SubmitContestEntryRequest): NetworkResult<Boolean> {
        return try {
            val response = recipeApi.submitContestEntry(contestId, request)
            val body = response.body()
            if (response.isSuccessful && body != null && body.success) {
                NetworkResult.Success(true)
            } else {
                NetworkResult.Error(extractErrorMessage(response, body?.message, "Unable to submit contest entry."))
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getCommunityEntries(contestId: Int, orderByVotes: Boolean = true): NetworkResult<List<ContestEntryDto>> {
        return try {
            val response = recipeApi.getCommunityEntries(contestId, orderByVotes)
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to load community entries.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun voteContestEntry(entryId: Int, guestEmail: String? = null): NetworkResult<VoteEntryResponseDto> {
        return try {
            val response = recipeApi.voteContestEntry(entryId, VoteEntryRequest(guestEmail))
            val body = response.body()
            if (response.isSuccessful && body != null && body.success && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(extractErrorMessage(response, body?.message, "Unable to record your vote."))
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun unvoteContestEntry(entryId: Int, guestEmail: String? = null): NetworkResult<VoteEntryResponseDto> {
        return try {
            val response = recipeApi.unvoteContestEntry(entryId, guestEmail)
            val body = response.body()
            if (response.isSuccessful && body != null && body.success && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(extractErrorMessage(response, body?.message, "Unable to remove your vote."))
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getAnnouncements(): NetworkResult<List<AnnouncementDto>> {
        return try {
            val response = recipeApi.getAnnouncements()
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to load winner announcements.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getRecipeFeedbacks(recipeId: Int): NetworkResult<List<FeedbackDto>> {
        return try {
            val response = recipeApi.getRecipeFeedbacks(recipeId)
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to load reviews.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun createFeedback(request: CreateFeedbackRequest): NetworkResult<FeedbackDto> {
        return try {
            val response = recipeApi.createFeedback(request)
            val body = response.body()
            if (response.isSuccessful && body != null && body.success && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(extractErrorMessage(response, body?.message, "Unable to submit feedback."))
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getFaqs(): NetworkResult<List<FaqDto>> {
        return try {
            val response = recipeApi.getFaqs()
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to load FAQs.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun getNotificationsSummary(): NetworkResult<NotificationSummaryDto> {
        return try {
            val response = recipeApi.getNotificationsSummary()
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(body?.message ?: "Unable to load notifications.")
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    suspend fun markNotificationRead(id: Int): Boolean {
        return try {
            recipeApi.markNotificationRead(id).isSuccessful
        } catch (_: Exception) {
            false
        }
    }

    suspend fun markAllNotificationsRead(): Boolean {
        return try {
            recipeApi.markAllNotificationsRead().isSuccessful
        } catch (_: Exception) {
            false
        }
    }

    suspend fun getUserProfile(): NetworkResult<UserDto> {
        return try {
            val response = recipeApi.getUserProfile()
            val body = response.body()
            if (response.isSuccessful && body != null && body.data != null) {
                NetworkResult.Success(body.data)
            } else {
                NetworkResult.Error(
                    message = extractErrorMessage(response, body?.message, "Unable to load profile."),
                    statusCode = response.code()
                )
            }
        } catch (e: Exception) {
            NetworkResult.Error(e.localizedMessage ?: "Network connection error.")
        }
    }

    private fun extractErrorMessage(response: Response<*>, bodyMessage: String?, fallback: String): String {
        if (!bodyMessage.isNullOrBlank()) return bodyMessage
        return try {
            val raw = response.errorBody()?.string()?.takeIf { it.isNotBlank() } ?: return fallback
            val json = JsonParser.parseString(raw).asJsonObject
            json.get("message")?.takeIf { !it.isJsonNull }?.asString?.takeIf { it.isNotBlank() }
                ?: fallback
        } catch (_: Exception) {
            fallback
        }
    }
}
