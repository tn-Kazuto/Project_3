package com.jamesthew.culinary.presentation.studio

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.jamesthew.culinary.core.network.NetworkResult
import com.jamesthew.culinary.data.remote.model.*
import com.jamesthew.culinary.data.repository.AuthRepository
import com.jamesthew.culinary.data.repository.RecipeRepository
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.firstOrNull
import kotlinx.coroutines.launch
import javax.inject.Inject

data class MyRecipesUiState(
    val isLoading: Boolean = true,
    val recipes: List<RecipeDto> = emptyList(),
    val tips: List<TipDto> = emptyList(),
    val categories: List<CategoryDto> = emptyList(),
    val userRole: String? = null,
    val userProfile: UserDto? = null,
    val isSubmitting: Boolean = false,
    val isUploadingImage: Boolean = false,
    val uploadError: String? = null,
    val isUploadingVideo: Boolean = false,
    val videoUploadError: String? = null,
    val statusMessage: String? = null,
    val statusIsError: Boolean = false,
    val error: String? = null
) {
    val isAdmin: Boolean
        get() = userRole.equals("ADMIN", ignoreCase = true)

    /** Matches backend AppConstants.RoleGroups.TipCreators = "ADMIN,MEMBER". */
    val canManageTips: Boolean
        get() = !userRole.equals("CHEF", ignoreCase = true)
}

@HiltViewModel
class MyRecipesViewModel @Inject constructor(
    private val recipeRepository: RecipeRepository,
    private val authRepository: AuthRepository
) : ViewModel() {

    private val _uiState = MutableStateFlow(MyRecipesUiState())
    val uiState: StateFlow<MyRecipesUiState> = _uiState.asStateFlow()

    init {
        loadAll()
    }

    fun clearStatusMessage() {
        _uiState.value = _uiState.value.copy(statusMessage = null, statusIsError = false)
    }

    fun clearUploadError() {
        _uiState.value = _uiState.value.copy(uploadError = null)
    }

    fun clearVideoUploadError() {
        _uiState.value = _uiState.value.copy(videoUploadError = null)
    }

    fun loadAll() {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            val role = authRepository.roleFlow.firstOrNull()
            val profileRes = recipeRepository.getUserProfile()
            val resolvedRole = (profileRes as? NetworkResult.Success)?.data?.role ?: role
            val allowTips = !resolvedRole.equals("CHEF", ignoreCase = true)

            val recRes = recipeRepository.getMyRecipes()
            val tipRes = if (allowTips) recipeRepository.getMyTips() else NetworkResult.Success(emptyList())
            val catRes = recipeRepository.getCategories()

            val loadError = (recRes as? NetworkResult.Error)?.message
                ?: if (allowTips) (tipRes as? NetworkResult.Error)?.message else null

            _uiState.value = _uiState.value.copy(
                isLoading = false,
                userRole = resolvedRole,
                userProfile = (profileRes as? NetworkResult.Success)?.data ?: _uiState.value.userProfile,
                recipes = (recRes as? NetworkResult.Success)?.data ?: _uiState.value.recipes,
                tips = (tipRes as? NetworkResult.Success)?.data ?: _uiState.value.tips,
                categories = (catRes as? NetworkResult.Success)?.data ?: _uiState.value.categories,
                error = loadError
            )
        }
    }

    fun createRecipe(request: CreateRecipeRequest, onSuccess: () -> Unit) {
        viewModelScope.launch {
            val isAdmin = _uiState.value.isAdmin
            val sanitized = request.copy(isFree = isAdmin && request.isFree)
            _uiState.value = _uiState.value.copy(isSubmitting = true, statusMessage = null, statusIsError = false)
            when (val res = recipeRepository.createRecipe(sanitized)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = "Recipe published successfully!",
                        statusIsError = false
                    )
                    loadAll()
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = res.message,
                        statusIsError = true
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isSubmitting = false)
                }
            }
        }
    }

    fun updateRecipe(id: Int, request: UpdateRecipeRequest, onSuccess: () -> Unit) {
        viewModelScope.launch {
            val isAdmin = _uiState.value.isAdmin
            val sanitized = request.copy(isFree = isAdmin && request.isFree)
            _uiState.value = _uiState.value.copy(isSubmitting = true, statusMessage = null, statusIsError = false)
            when (val res = recipeRepository.updateRecipe(id, sanitized)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = "Recipe updated successfully!",
                        statusIsError = false
                    )
                    loadAll()
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = res.message,
                        statusIsError = true
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isSubmitting = false)
                }
            }
        }
    }

    fun deleteRecipe(id: Int) {
        viewModelScope.launch {
            when (val res = recipeRepository.deleteRecipeWithResult(id)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        recipes = _uiState.value.recipes.filterNot { it.recipeId == id },
                        statusMessage = "Recipe deleted.",
                        statusIsError = false
                    )
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        statusMessage = res.message,
                        statusIsError = true
                    )
                }
                else -> {}
            }
        }
    }

    fun createTip(request: CreateTipRequest, onSuccess: () -> Unit) {
        viewModelScope.launch {
            val isAdmin = _uiState.value.isAdmin
            val sanitized = request.copy(isFree = isAdmin && request.isFree)
            _uiState.value = _uiState.value.copy(isSubmitting = true, statusMessage = null, statusIsError = false)
            when (val res = recipeRepository.createTip(sanitized)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = "Culinary tip published successfully!",
                        statusIsError = false
                    )
                    loadAll()
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = res.message,
                        statusIsError = true
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isSubmitting = false)
                }
            }
        }
    }

    fun updateTip(id: Int, request: UpdateTipRequest, onSuccess: () -> Unit) {
        viewModelScope.launch {
            val isAdmin = _uiState.value.isAdmin
            val sanitized = request.copy(isFree = isAdmin && request.isFree)
            _uiState.value = _uiState.value.copy(isSubmitting = true, statusMessage = null, statusIsError = false)
            when (val res = recipeRepository.updateTip(id, sanitized)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = "Culinary tip updated successfully!",
                        statusIsError = false
                    )
                    loadAll()
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = res.message,
                        statusIsError = true
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isSubmitting = false)
                }
            }
        }
    }

    fun deleteTip(id: Int) {
        viewModelScope.launch {
            when (val res = recipeRepository.deleteTipWithResult(id)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        tips = _uiState.value.tips.filterNot { it.tipId == id },
                        statusMessage = "Culinary tip deleted.",
                        statusIsError = false
                    )
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        statusMessage = res.message,
                        statusIsError = true
                    )
                }
                else -> {}
            }
        }
    }

    fun uploadRecipeImage(
        bytes: ByteArray,
        fileName: String,
        mimeType: String,
        onUploaded: (String) -> Unit
    ) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isUploadingImage = true, uploadError = null)
            when (val res = recipeRepository.uploadImage(bytes, fileName, mimeType, folder = "recipes")) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(isUploadingImage = false, uploadError = null)
                    onUploaded(res.data)
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isUploadingImage = false,
                        uploadError = res.message
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isUploadingImage = false)
                }
            }
        }
    }

    fun uploadStudioVideo(
        bytes: ByteArray,
        fileName: String,
        mimeType: String,
        onUploaded: (String) -> Unit
    ) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isUploadingVideo = true, videoUploadError = null)
            when (val res = recipeRepository.uploadVideo(bytes, fileName, mimeType)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(isUploadingVideo = false, videoUploadError = null)
                    onUploaded(res.data)
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isUploadingVideo = false,
                        videoUploadError = res.message
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isUploadingVideo = false)
                }
            }
        }
    }
}
