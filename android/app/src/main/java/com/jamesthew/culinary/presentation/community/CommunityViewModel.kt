package com.jamesthew.culinary.presentation.community

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.jamesthew.culinary.core.network.NetworkResult
import com.jamesthew.culinary.data.remote.model.CreateFeedbackRequest
import com.jamesthew.culinary.data.remote.model.FaqDto
import com.jamesthew.culinary.data.remote.model.RevenueStatsDto
import com.jamesthew.culinary.data.repository.AuthRepository
import com.jamesthew.culinary.data.repository.RecipeRepository
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.firstOrNull
import kotlinx.coroutines.launch
import javax.inject.Inject

data class CommunityUiState(
    val isLoading: Boolean = false,
    val faqs: List<FaqDto> = emptyList(),
    val revenueStats: RevenueStatsDto? = null,
    val isAuthenticated: Boolean = false,
    val isSubmittingFeedback: Boolean = false,
    val feedbackSuccess: String? = null,
    val error: String? = null
)

@HiltViewModel
class CommunityViewModel @Inject constructor(
    private val recipeRepository: RecipeRepository,
    private val authRepository: AuthRepository
) : ViewModel() {

    private val _uiState = MutableStateFlow(CommunityUiState())
    val uiState: StateFlow<CommunityUiState> = _uiState.asStateFlow()

    fun loadFaqs() {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            when (val res = recipeRepository.getFaqs()) {
                is NetworkResult.Success -> _uiState.value = _uiState.value.copy(isLoading = false, faqs = res.data)
                is NetworkResult.Error -> _uiState.value = _uiState.value.copy(isLoading = false, error = res.message)
                else -> {}
            }
        }
    }

    fun checkAuth() {
        viewModelScope.launch {
            val isLoggedIn = !authRepository.roleFlow.firstOrNull().isNullOrBlank()
            _uiState.value = _uiState.value.copy(isAuthenticated = isLoggedIn)
        }
    }

    fun submitGeneralFeedback(senderName: String?, senderEmail: String?, comment: String) {
        if (comment.isBlank()) {
            _uiState.value = _uiState.value.copy(error = "Please write your feedback message.")
            return
        }
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isSubmittingFeedback = true, error = null, feedbackSuccess = null)
            val res = recipeRepository.createFeedback(
                CreateFeedbackRequest(
                    recipeId = null,
                    senderName = senderName?.trim()?.ifBlank { null },
                    senderEmail = senderEmail?.trim()?.ifBlank { null },
                    comment = comment.trim()
                )
            )
            when (res) {
                is NetworkResult.Success -> _uiState.value = _uiState.value.copy(
                    isSubmittingFeedback = false,
                    feedbackSuccess = "Thank you! Chef James Thew and our culinary team have received your feedback."
                )
                is NetworkResult.Error -> _uiState.value = _uiState.value.copy(
                    isSubmittingFeedback = false,
                    error = res.message
                )
                else -> {}
            }
        }
    }

    fun loadAdminRevenue() {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            when (val res = authRepository.getAdminRevenue()) {
                is NetworkResult.Success -> _uiState.value = _uiState.value.copy(isLoading = false, revenueStats = res.data)
                is NetworkResult.Error -> _uiState.value = _uiState.value.copy(isLoading = false, error = res.message)
                else -> {}
            }
        }
    }
}
