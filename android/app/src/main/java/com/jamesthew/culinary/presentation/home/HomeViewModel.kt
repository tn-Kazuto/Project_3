package com.jamesthew.culinary.presentation.home

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.jamesthew.culinary.core.datastore.TokenManager
import com.jamesthew.culinary.core.i18n.stringsForLanguage
import com.jamesthew.culinary.core.network.NetworkResult
import com.jamesthew.culinary.data.remote.model.*
import com.jamesthew.culinary.data.repository.AuthRepository
import com.jamesthew.culinary.data.repository.RecipeRepository
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch
import javax.inject.Inject

data class HomeUiState(
    val selectedTab: Int = 0,
    val isLoading: Boolean = false,
    val recipes: List<RecipeDto> = emptyList(),
    val recipePage: Int = 1,
    val recipeTotalPages: Int = 1,
    val recipeTotalCount: Int = 0,
    val categories: List<CategoryDto> = emptyList(),
    val tips: List<TipDto> = emptyList(),
    val isTipsLoading: Boolean = false,
    val tipPage: Int = 1,
    val tipTotalPages: Int = 1,
    val tipTotalCount: Int = 0,
    val contests: List<ContestDto> = emptyList(),
    val announcements: List<AnnouncementDto> = emptyList(),
    val notifications: List<NotificationDto> = emptyList(),
    val unreadCount: Int = 0,
    val userProfile: UserDto? = null,
    val selectedCategoryId: Int? = null,
    val accessTierFilter: String = "ALL", // ALL, FREE, VIP
    val searchQuery: String = "",
    val tipSearchQuery: String = "",
    val contestSearchQuery: String = "",
    val votingEntries: List<ContestEntryDto> = emptyList(),
    val isVotingLoading: Boolean = false,
    val votingSortByVotes: Boolean = true,
    val votingFeedbackMessage: String? = null,
    val votingFeedbackIsError: Boolean = false,
    val isSubmittingEntry: Boolean = false,
    val contestModalError: String? = null,
    val actionMessage: String? = null,
    val error: String? = null,
    val userRole: String? = null,
    val languageCode: String = TokenManager.LANG_EN
)

@HiltViewModel
class HomeViewModel @Inject constructor(
    private val recipeRepository: RecipeRepository,
    private val authRepository: AuthRepository,
    private val tokenManager: TokenManager
) : ViewModel() {

    private val _uiState = MutableStateFlow(HomeUiState())
    val uiState: StateFlow<HomeUiState> = _uiState.asStateFlow()

    init {
        observeLanguage()
        observeUserRole()
        loadInitialData()
    }

    private fun observeLanguage() {
        viewModelScope.launch {
            tokenManager.languageFlow.collect { code ->
                _uiState.value = _uiState.value.copy(languageCode = code)
            }
        }
    }

    fun selectLanguage(languageCode: String) {
        viewModelScope.launch {
            tokenManager.saveLanguage(languageCode)
            _uiState.value = _uiState.value.copy(
                languageCode = languageCode,
                actionMessage = stringsForLanguage(languageCode).languageChangedMessage
            )
        }
    }

    private fun observeUserRole() {
        viewModelScope.launch {
            authRepository.roleFlow.collect { role ->
                val changed = _uiState.value.userRole != role
                _uiState.value = _uiState.value.copy(userRole = role)
                if (role != null) {
                    loadNotifications()
                    loadUserProfile()
                } else {
                    _uiState.value = _uiState.value.copy(
                        notifications = emptyList(),
                        unreadCount = 0,
                        userProfile = null
                    )
                }
                if (changed) {
                    loadRecipes()
                    loadTips()
                }
            }
        }
    }

    fun clearActionMessage() {
        _uiState.value = _uiState.value.copy(actionMessage = null)
    }

    fun selectTab(index: Int) {
        _uiState.value = _uiState.value.copy(selectedTab = index, actionMessage = null)
        when (index) {
            1 -> if (_uiState.value.tips.isEmpty()) loadTips()
            2 -> {
                if (_uiState.value.contests.isEmpty()) loadContests()
                if (_uiState.value.announcements.isEmpty()) loadAnnouncements()
            }
            3 -> if (_uiState.value.userRole != null) {
                loadNotifications()
                loadUserProfile()
            }
        }
    }

    fun loadInitialData() {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            loadCategories()
            loadRecipes()
            loadTips()
            loadContests()
            loadAnnouncements()
            if (_uiState.value.userRole != null) {
                loadNotifications()
                loadUserProfile()
            }
        }
    }

    private suspend fun loadCategories() {
        when (val result = recipeRepository.getCategories()) {
            is NetworkResult.Success -> _uiState.value = _uiState.value.copy(categories = result.data)
            else -> {}
        }
    }

    fun selectCategory(categoryId: Int?) {
        val newCat = if (_uiState.value.selectedCategoryId == categoryId) null else categoryId
        _uiState.value = _uiState.value.copy(selectedCategoryId = newCat)
        loadRecipes(page = 1)
    }

    fun selectAccessTier(tier: String) {
        _uiState.value = _uiState.value.copy(accessTierFilter = tier)
        loadRecipes(page = 1)
    }

    fun searchRecipes(query: String) {
        _uiState.value = _uiState.value.copy(searchQuery = query)
        loadRecipes(page = 1)
    }

    fun searchTips(query: String) {
        _uiState.value = _uiState.value.copy(tipSearchQuery = query)
        loadTips(page = 1)
    }

    fun searchContests(query: String) {
        _uiState.value = _uiState.value.copy(contestSearchQuery = query)
    }

    fun goToRecipePage(page: Int) {
        val clamped = page.coerceIn(1, _uiState.value.recipeTotalPages.coerceAtLeast(1))
        if (clamped != _uiState.value.recipePage) {
            loadRecipes(page = clamped)
        }
    }

    fun goToTipPage(page: Int) {
        val clamped = page.coerceIn(1, _uiState.value.tipTotalPages.coerceAtLeast(1))
        if (clamped != _uiState.value.tipPage) {
            loadTips(page = clamped)
        }
    }

    fun loadRecipes(page: Int = _uiState.value.recipePage) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            val state = _uiState.value
            // Guests also receive members-only recipes as locked previews (same as the web catalog).
            val isFreeOnly = when {
                state.accessTierFilter == "FREE" -> true
                state.accessTierFilter == "VIP" -> false
                else -> null
            }

            when (val result = recipeRepository.getRecipesPaged(
                page = page,
                pageSize = 6,
                search = state.searchQuery.ifBlank { null },
                categoryId = state.selectedCategoryId,
                isFreeOnly = isFreeOnly
            )) {
                is NetworkResult.Success -> {
                    val paged = result.data
                    _uiState.value = _uiState.value.copy(
                        isLoading = false,
                        recipes = paged.items,
                        recipePage = paged.pageIndex.coerceAtLeast(1),
                        recipeTotalPages = paged.totalPages.coerceAtLeast(1),
                        recipeTotalCount = paged.totalCount
                    )
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(isLoading = false, error = result.message)
                }
                else -> {}
            }
        }
    }

    fun loadTips(page: Int = _uiState.value.tipPage) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isTipsLoading = true)
            val search = _uiState.value.tipSearchQuery.ifBlank { null }
            when (val result = recipeRepository.getTipsPaged(page = page, pageSize = 4, search = search)) {
                is NetworkResult.Success -> {
                    val paged = result.data
                    _uiState.value = _uiState.value.copy(
                        isTipsLoading = false,
                        tips = paged.items,
                        tipPage = paged.pageIndex.coerceAtLeast(1),
                        tipTotalPages = paged.totalPages.coerceAtLeast(1),
                        tipTotalCount = paged.totalCount
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isTipsLoading = false)
                }
            }
        }
    }

    fun loadContests() {
        viewModelScope.launch {
            when (val result = recipeRepository.getContests()) {
                is NetworkResult.Success -> _uiState.value = _uiState.value.copy(contests = result.data)
                else -> {}
            }
        }
    }

    fun loadAnnouncements() {
        viewModelScope.launch {
            when (val result = recipeRepository.getAnnouncements()) {
                is NetworkResult.Success -> _uiState.value = _uiState.value.copy(announcements = result.data)
                else -> {}
            }
        }
    }

    fun clearContestModalState() {
        _uiState.value = _uiState.value.copy(
            contestModalError = null,
            votingFeedbackMessage = null,
            votingFeedbackIsError = false
        )
    }

    fun submitContestEntry(contestId: Int, request: SubmitContestEntryRequest, onSuccess: () -> Unit) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isSubmittingEntry = true, contestModalError = null)
            when (val res = recipeRepository.submitContestEntry(contestId, request)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmittingEntry = false,
                        contestModalError = null,
                        actionMessage = "Your contest entry has been submitted!",
                        contests = _uiState.value.contests.map {
                            if (it.contestId == contestId) it.copy(entryCount = it.entryCount + 1) else it
                        }
                    )
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isSubmittingEntry = false,
                        contestModalError = res.message
                    )
                }
                else -> {
                    _uiState.value = _uiState.value.copy(isSubmittingEntry = false)
                }
            }
        }
    }

    fun loadCommunityEntries(contestId: Int, orderByVotes: Boolean = true) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(
                isVotingLoading = true,
                votingSortByVotes = orderByVotes,
                votingEntries = emptyList(),
                votingFeedbackMessage = null,
                votingFeedbackIsError = false
            )
            when (val res = recipeRepository.getCommunityEntries(contestId, orderByVotes = orderByVotes)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(isVotingLoading = false, votingEntries = res.data)
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        isVotingLoading = false,
                        votingFeedbackMessage = res.message,
                        votingFeedbackIsError = true
                    )
                }
                else -> {}
            }
        }
    }

    fun voteContestEntry(entryId: Int, guestEmail: String? = null) {
        viewModelScope.launch {
            val alreadyVoted = _uiState.value.votingEntries
                .firstOrNull { it.entryId == entryId }?.hasUserVoted == true
            val res = if (alreadyVoted) {
                recipeRepository.unvoteContestEntry(entryId, guestEmail)
            } else {
                recipeRepository.voteContestEntry(entryId, guestEmail)
            }
            when (res) {
                is NetworkResult.Success -> {
                    val hasVoted = res.data.hasVoted
                    val msg = res.data.message?.takeIf { it.isNotBlank() }
                        ?: if (hasVoted) "Your vote has been recorded!" else "Your vote has been removed."
                    _uiState.value = _uiState.value.copy(
                        actionMessage = if (hasVoted) "Vote recorded!" else "Vote removed.",
                        votingFeedbackMessage = msg,
                        votingFeedbackIsError = false,
                        votingEntries = _uiState.value.votingEntries.map {
                            if (it.entryId == entryId) {
                                it.copy(voteCount = res.data.newVoteCount, hasUserVoted = hasVoted)
                            } else {
                                it
                            }
                        }
                    )
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(
                        votingFeedbackMessage = res.message,
                        votingFeedbackIsError = true
                    )
                }
                else -> {}
            }
        }
    }

    fun loadNotifications() {
        viewModelScope.launch {
            when (val result = recipeRepository.getNotificationsSummary()) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        unreadCount = result.data.unreadCount,
                        notifications = result.data.recentNotifications
                    )
                }
                else -> {}
            }
        }
    }

    fun loadUserProfile() {
        viewModelScope.launch {
            when (val result = recipeRepository.getUserProfile()) {
                is NetworkResult.Success -> _uiState.value = _uiState.value.copy(userProfile = result.data)
                is NetworkResult.Error -> {
                    if (result.statusCode == 401) {
                        // Expired JWT: clear stale session so user isn't stuck in a broken VIP state
                        authRepository.logout()
                        _uiState.value = _uiState.value.copy(
                            userRole = null,
                            userProfile = null,
                            notifications = emptyList(),
                            unreadCount = 0
                        )
                        loadRecipes()
                        loadTips()
                    }
                }
                else -> {}
            }
        }
    }

    fun updateProfile(fullName: String, phone: String?, onSuccess: () -> Unit) {
        viewModelScope.launch {
            when (val res = authRepository.updateProfile(fullName, phone)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        userProfile = res.data,
                        actionMessage = "Profile updated successfully!"
                    )
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(actionMessage = res.message)
                }
                else -> {}
            }
        }
    }

    fun changePassword(currentPassword: String, newPassword: String, onSuccess: () -> Unit) {
        viewModelScope.launch {
            when (val res = authRepository.changePassword(currentPassword, newPassword)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(actionMessage = "Password changed successfully!")
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(actionMessage = res.message)
                }
                else -> {}
            }
        }
    }

    fun renewSubscription(request: RenewSubscriptionRequest, onSuccess: () -> Unit) {
        viewModelScope.launch {
            when (val res = authRepository.renewSubscription(request)) {
                is NetworkResult.Success -> {
                    _uiState.value = _uiState.value.copy(
                        userProfile = res.data,
                        actionMessage = "VIP Subscription renewed successfully!"
                    )
                    onSuccess()
                }
                is NetworkResult.Error -> {
                    _uiState.value = _uiState.value.copy(actionMessage = res.message)
                }
                else -> {}
            }
        }
    }

    fun markNotificationRead(id: Int) {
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

    fun markAllNotificationsRead() {
        viewModelScope.launch {
            if (recipeRepository.markAllNotificationsRead()) {
                val updated = _uiState.value.notifications.map { it.copy(isRead = true) }
                _uiState.value = _uiState.value.copy(notifications = updated, unreadCount = 0)
            }
        }
    }

    fun logout() {
        viewModelScope.launch {
            authRepository.logout()
            _uiState.value = _uiState.value.copy(
                userRole = null,
                userProfile = null,
                notifications = emptyList(),
                unreadCount = 0
            )
            loadRecipes()
        }
    }
}
