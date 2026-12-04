package com.jamesthew.culinary.presentation.studio

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.jamesthew.culinary.core.network.NetworkResult
import com.jamesthew.culinary.data.remote.model.*
import com.jamesthew.culinary.data.repository.RecipeRepository
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch
import javax.inject.Inject

data class MyRecipesUiState(
    val isLoading: Boolean = true,
    val recipes: List<RecipeDto> = emptyList(),
    val tips: List<TipDto> = emptyList(),
    val categories: List<CategoryDto> = emptyList(),
    val isSubmitting: Boolean = false,
    val statusMessage: String? = null,
    val error: String? = null
)

@HiltViewModel
class MyRecipesViewModel @Inject constructor(
    private val recipeRepository: RecipeRepository
) : ViewModel() {

    private val _uiState = MutableStateFlow(MyRecipesUiState())
    val uiState: StateFlow<MyRecipesUiState> = _uiState.asStateFlow()

    init {
        loadAll()
    }

    fun loadAll() {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            val recRes = recipeRepository.getMyRecipes()
            val tipRes = recipeRepository.getMyTips()
            val catRes = recipeRepository.getCategories()

            _uiState.value = _uiState.value.copy(
                isLoading = false,
                recipes = (recRes as? NetworkResult.Success)?.data ?: _uiState.value.recipes,
                tips = (tipRes as? NetworkResult.Success)?.data ?: _uiState.value.tips,
                categories = (catRes as? NetworkResult.Success)?.data ?: _uiState.value.categories,
                error = (recRes as? NetworkResult.Error)?.message
            )
        }
    }

    fun createRecipe(request: CreateRecipeRequest, onSuccess: () -> Unit) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isSubmitting = true, statusMessage = null)
            when (val res = recipeRepository.createRecipe(request)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = "Recipe published successfully!"
                    )
                    loadAll()
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = res.message
                    )
                }
                else -> {}
            }
        }
    }

    fun deleteRecipe(id: Int) {
        viewModelScope.launch {
            if (recipeRepository.deleteRecipe(id)) {
                _uiState.value = _uiState.value.copy(
                    recipes = _uiState.value.recipes.filterNot { it.recipeId == id },
                    statusMessage = "Recipe deleted."
                )
            }
        }
    }

    fun createTip(request: CreateTipRequest, onSuccess: () -> Unit) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isSubmitting = true, statusMessage = null)
            when (val res = recipeRepository.createTip(request)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = "Culinary tip published successfully!"
                    )
                    loadAll()
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmitting = false,
                        statusMessage = res.message
                    )
                }
                else -> {}
            }
        }
    }

    fun deleteTip(id: Int) {
        viewModelScope.launch {
            if (recipeRepository.deleteTip(id)) {
                _uiState.value = _uiState.value.copy(
                    tips = _uiState.value.tips.filterNot { it.tipId == id },
                    statusMessage = "Tip deleted."
                )
            }
        }
    }
}
