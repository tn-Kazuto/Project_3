package com.jamesthew.culinary.presentation.recipe

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.jamesthew.culinary.core.network.NetworkResult
import com.jamesthew.culinary.data.remote.model.CreateFeedbackRequest
import com.jamesthew.culinary.data.remote.model.FeedbackDto
import com.jamesthew.culinary.data.remote.model.RecipeDto
import com.jamesthew.culinary.data.repository.AuthRepository
import com.jamesthew.culinary.data.repository.RecipeRepository
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.firstOrNull
import kotlinx.coroutines.launch
import javax.inject.Inject

data class RecipeDetailUiState(
    val isLoading: Boolean = true,
    val recipe: RecipeDto? = null,
    val feedbacks: List<FeedbackDto> = emptyList(),
    val isAuthenticated: Boolean = false,
    val isSubmittingFeedback: Boolean = false,
    val feedbackStatusMessage: String? = null,
    val error: String? = null
)

@HiltViewModel
class RecipeDetailViewModel @Inject constructor(
    private val recipeRepository: RecipeRepository,
    private val authRepository: AuthRepository
) : ViewModel() {

    private val _uiState = MutableStateFlow(RecipeDetailUiState())
    val uiState: StateFlow<RecipeDetailUiState> = _uiState.asStateFlow()

    fun loadRecipe(recipeId: Int) {
        viewModelScope.launch {
            val isLoggedIn = !authRepository.roleFlow.firstOrNull().isNullOrBlank()
            _uiState.value = RecipeDetailUiState(isLoading = true, isAuthenticated = isLoggedIn)
            when (val result = recipeRepository.getRecipeById(recipeId)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isLoading = false,
                        recipe = result.data,
                        error = null
                    )
                    loadFeedbacks(recipeId)
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isLoading = false,
                        error = result.message
                    )
                }
                else -> {}
            }
        }
    }

    private fun loadFeedbacks(recipeId: Int) {
        viewModelScope.launch {
            when (val res = recipeRepository.getRecipeFeedbacks(recipeId)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(feedbacks = res.data)
                }
                else -> {}
            }
        }
    }

    fun submitFeedback(
        recipeId: Int,
        senderName: String?,
        senderEmail: String?,
        comment: String,
        rating: Int? = null,
        onSuccess: () -> Unit = {}
    ) {
        if (comment.isBlank()) {
            _uiState.value = _uiState.value.copy(feedbackStatusMessage = "Please enter your review comment.")
            return
        }
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isSubmittingFeedback = true, feedbackStatusMessage = null)
            val res = recipeRepository.createFeedback(
                CreateFeedbackRequest(
                    recipeId = recipeId,
                    senderName = senderName?.trim()?.ifBlank { null },
                    senderEmail = senderEmail?.trim()?.ifBlank { null },
                    comment = comment.trim(),
                    rating = rating?.takeIf { it in 1..5 }
                )
            )
            when (res) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmittingFeedback = false,
                        feedbackStatusMessage = "Thank you! Your review has been posted."
                    )
                    loadFeedbacks(recipeId)
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmittingFeedback = false,
                        feedbackStatusMessage = res.message
                    )
                }
                else -> {}
            }
        }
    }

    fun recordShare(recipeId: Int) {
        viewModelScope.launch {
            if (recipeRepository.shareRecipe(recipeId)) {
                val current = _uiState.value.recipe
                if (current != null) {
                    _uiState.value = _uiState.value.copy(
                        recipe = current.copy(shareCount = current.shareCount + 1)
                    )
                }
            }
        }
    }
}
