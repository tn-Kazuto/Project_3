package com.jamesthew.culinary.presentation.notifications

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.jamesthew.culinary.core.network.NetworkResult
import com.jamesthew.culinary.data.remote.model.NotificationDto
import com.jamesthew.culinary.data.repository.RecipeRepository
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch
import javax.inject.Inject

data class NotificationsUiState(
    val isLoading: Boolean = false,
    val error: String? = null,
    val notifications: List<NotificationDto> = emptyList(),
    val unreadCount: Int = 0
)

@HiltViewModel
class NotificationsViewModel @Inject constructor(
    private val recipeRepository: RecipeRepository
) : ViewModel() {

    private val _uiState = MutableStateFlow(NotificationsUiState())
    val uiState: StateFlow<NotificationsUiState> = _uiState.asStateFlow()

    init {
        loadNotifications()
    }

    fun loadNotifications() {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            when (val result = recipeRepository.getNotificationsSummary()) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isLoading = false,
                        notifications = result.data.recentNotifications,
                        unreadCount = result.data.unreadCount
                    )
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isLoading = false,
                        error = result.message
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isLoading = false)
                }
            }
        }
    }

    fun markRead(id: Int) {
        viewModelScope.launch {
            if (recipeRepository.markNotificationRead(id)) {
                val updated = _uiState.value.notifications.map {
                    if (it.notificationId == id) it.copy(isRead = true) else it
                }
                _uiState.value = _uiState.value.copy(
                    notifications = updated,
                    unreadCount = updated.count { !it.isRead }
                )
            }
        }
    }

    fun markAllRead() {
        viewModelScope.launch {
            if (recipeRepository.markAllNotificationsRead()) {
                val updated = _uiState.value.notifications.map { it.copy(isRead = true) }
                _uiState.value = _uiState.value.copy(
                    notifications = updated,
                    unreadCount = 0
                )
            }
        }
    }
}
