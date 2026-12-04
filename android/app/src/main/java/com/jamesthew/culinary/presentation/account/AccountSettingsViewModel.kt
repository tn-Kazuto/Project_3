package com.jamesthew.culinary.presentation.account

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.jamesthew.culinary.core.network.NetworkResult
import com.jamesthew.culinary.data.remote.model.RenewSubscriptionRequest
import com.jamesthew.culinary.data.remote.model.UserDto
import com.jamesthew.culinary.data.repository.AuthRepository
import com.jamesthew.culinary.data.repository.RecipeRepository
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch
import javax.inject.Inject

data class AccountSettingsUiState(
    val isLoadingProfile: Boolean = false,
    val isSavingProfile: Boolean = false,
    val isChangingPassword: Boolean = false,
    val isRenewingVip: Boolean = false,
    val userProfile: UserDto? = null,
    val successMessage: String? = null,
    val errorMessage: String? = null
)

@HiltViewModel
class AccountSettingsViewModel @Inject constructor(
    private val authRepository: AuthRepository,
    private val recipeRepository: RecipeRepository
) : ViewModel() {

    private val _uiState = MutableStateFlow(AccountSettingsUiState())
    val uiState: StateFlow<AccountSettingsUiState> = _uiState.asStateFlow()

    init {
        loadProfile()
    }

    fun loadProfile() {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoadingProfile = true)
            when (val res = recipeRepository.getUserProfile()) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isLoadingProfile = false,
                        userProfile = res.data
                    )
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isLoadingProfile = false,
                        errorMessage = res.message
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isLoadingProfile = false)
                }
            }
        }
    }

    fun updateProfile(fullName: String, phone: String?) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(
                isSavingProfile = true,
                successMessage = null,
                errorMessage = null
            )
            when (val res = authRepository.updateProfile(fullName, phone)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isSavingProfile = false,
                        userProfile = res.data,
                        successMessage = "Profile updated successfully."
                    )
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isSavingProfile = false,
                        errorMessage = res.message
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isSavingProfile = false)
                }
            }
        }
    }

    fun changePassword(currentPassword: String, newPassword: String, onSuccess: () -> Unit) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(
                isChangingPassword = true,
                successMessage = null,
                errorMessage = null
            )
            when (val res = authRepository.changePassword(currentPassword, newPassword)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isChangingPassword = false,
                        successMessage = "Password updated successfully."
                    )
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isChangingPassword = false,
                        errorMessage = res.message
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isChangingPassword = false)
                }
            }
        }
    }

    fun renewSubscription(request: RenewSubscriptionRequest, onSuccess: () -> Unit) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(
                isRenewingVip = true,
                successMessage = null,
                errorMessage = null
            )
            when (val res = authRepository.renewSubscription(request)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isRenewingVip = false,
                        userProfile = res.data,
                        successMessage = "VIP Membership renewed successfully!"
                    )
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isRenewingVip = false,
                        errorMessage = res.message
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isRenewingVip = false)
                }
            }
        }
    }
}
