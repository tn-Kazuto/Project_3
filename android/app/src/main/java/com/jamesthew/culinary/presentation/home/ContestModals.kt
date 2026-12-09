package com.jamesthew.culinary.presentation.home

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.compose.ui.window.Dialog
import androidx.compose.ui.window.DialogProperties
import com.jamesthew.culinary.core.i18n.LocalAppStrings
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.*
import com.jamesthew.culinary.presentation.common.LuxuryBadge
import java.time.LocalDate
import java.time.LocalDateTime
import java.time.format.DateTimeFormatter
import java.util.Locale

@Composable
fun SubmitContestEntryDialog(
    contest: ContestDto,
    isAuthenticated: Boolean,
    userProfile: UserDto?,
    isSubmitting: Boolean,
    errorMessage: String?,
    onDismiss: () -> Unit,
    onSubmit: (SubmitContestEntryRequest) -> Unit
) {
    var title by remember { mutableStateOf("") }
    var ingredients by remember { mutableStateOf("") }
    var procedure by remember { mutableStateOf("") }
    var tipContent by remember { mutableStateOf("") }
    var guestName by remember { mutableStateOf("") }
    var guestEmail by remember { mutableStateOf("") }
    var localError by remember { mutableStateOf<String?>(null) }

    val s = LocalAppStrings.current
    val isRecipe = !contest.contestType.equals("TIP", ignoreCase = true)
    val canSubmit = !isSubmitting &&
        title.isNotBlank() &&
        (isAuthenticated || (guestName.isNotBlank() && guestEmail.isNotBlank())) &&
        (if (isRecipe) ingredients.isNotBlank() && procedure.isNotBlank() else tipContent.isNotBlank())

    ContestModalShell(
        eyebrow = if (isRecipe) "ENTER CONTEST · RECIPE CHALLENGE" else "ENTER CONTEST · CULINARY TIP",
        title = contest.title,
        onDismiss = onDismiss,
        footer = {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                OutlinedButton(
                    onClick = onDismiss,
                    enabled = !isSubmitting,
                    modifier = Modifier.weight(1f).height(46.dp),
                    shape = RoundedCornerShape(8.dp),
                    border = BorderStroke(1.dp, LuxuryBorderLight)
                ) {
                    Text(s.cancel, color = LuxuryInkPrimary, fontWeight = FontWeight.SemiBold)
                }
                Button(
                    onClick = {
                        if (!isAuthenticated && !isValidEmail(guestEmail.trim())) {
                            localError = "Please enter a valid email address so we can contact you if you win."
                            return@Button
                        }
                        localError = null
                        onSubmit(
                            SubmitContestEntryRequest(
                                title = title.trim(),
                                ingredients = if (isRecipe) ingredients.trim() else null,
                                cookingProcedure = if (isRecipe) procedure.trim() else null,
                                tipContent = if (!isRecipe) tipContent.trim() else null,
                                guestName = if (!isAuthenticated) guestName.trim() else null,
                                guestEmail = if (!isAuthenticated) guestEmail.trim() else null
                            )
                        )
                    },
                    enabled = canSubmit,
                    modifier = Modifier.weight(1.5f).height(46.dp),
                    shape = RoundedCornerShape(8.dp),
                    colors = ButtonDefaults.buttonColors(
                        containerColor = LuxuryCharcoal,
                        contentColor = LuxuryTextOnDark
                    )
                ) {
                    if (isSubmitting) {
                        CircularProgressIndicator(
                            color = LuxuryGoldLight,
                            strokeWidth = 2.dp,
                            modifier = Modifier.size(18.dp)
                        )
                        Spacer(modifier = Modifier.width(8.dp))
                        Text(s.submittingEntry, fontWeight = FontWeight.Bold)
                    } else {
                        Icon(Icons.Default.EmojiEvents, contentDescription = null, tint = LuxuryGoldLight, modifier = Modifier.size(18.dp))
                        Spacer(modifier = Modifier.width(6.dp))
                        Text(s.submitEntry, fontWeight = FontWeight.Bold)
                    }
                }
            }
        }
    ) {
        // Contest Brief Card
        ContestBriefCard(contest = contest)

        val bannerError = localError ?: errorMessage
        if (!bannerError.isNullOrBlank()) {
            ModalStatusBanner(text = bannerError, isError = true)
        }

        // Submitter Identity Section
        Surface(
            color = LuxuryCardWhite,
            shape = RoundedCornerShape(10.dp),
            border = BorderStroke(1.dp, LuxuryBorderLight),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(
                modifier = Modifier.padding(14.dp),
                verticalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                Row(
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.spacedBy(6.dp)
                ) {
                    Icon(
                        imageVector = if (isAuthenticated) Icons.Default.WorkspacePremium else Icons.Default.Person,
                        contentDescription = null,
                        tint = LuxuryGoldDark,
                        modifier = Modifier.size(16.dp)
                    )
                    Text(
                        text = if (isAuthenticated) "VIP MEMBER PARTICIPANT" else "GUEST PARTICIPANT",
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            fontWeight = FontWeight.Bold,
                            letterSpacing = 1.sp
                        )
                    )
                }

                if (isAuthenticated) {
                    Text(
                        text = "Submitting as ${userProfile?.fullName?.ifBlank { "VIP Member" } ?: "VIP Member"}" +
                            (userProfile?.email?.takeIf { it.isNotBlank() }?.let { " ($it)" } ?: ""),
                        style = MaterialTheme.typography.bodyMedium.copy(
                            color = LuxuryInkPrimary,
                            fontWeight = FontWeight.Medium
                        )
                    )
                } else {
                    Text(
                        text = "No account needed to compete. Provide your name and email so Chef James Thew can notify winners.",
                        style = MaterialTheme.typography.bodySmall.copy(color = LuxuryInkSecondary)
                    )
                    OutlinedTextField(
                        value = guestName,
                        onValueChange = { guestName = it; localError = null },
                        label = { Text("Your Full Name *") },
                        placeholder = { Text("e.g. Sophia Laurent") },
                        leadingIcon = { Icon(Icons.Default.Person, contentDescription = null, tint = LuxuryGoldDark) },
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth()
                    )
                    OutlinedTextField(
                        value = guestEmail,
                        onValueChange = { guestEmail = it; localError = null },
                        label = { Text("Your Email Address *") },
                        placeholder = { Text("name@example.com") },
                        leadingIcon = { Icon(Icons.Default.Email, contentDescription = null, tint = LuxuryGoldDark) },
                        keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Email),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth()
                    )
                }
            }
        }

        // Submission Details Form
        Surface(
            color = LuxuryCardWhite,
            shape = RoundedCornerShape(10.dp),
            border = BorderStroke(1.dp, LuxuryBorderLight),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(
                modifier = Modifier.padding(14.dp),
                verticalArrangement = Arrangement.spacedBy(12.dp)
            ) {
                Row(
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.spacedBy(6.dp)
                ) {
                    Icon(
                        imageVector = if (isRecipe) Icons.Default.RestaurantMenu else Icons.Default.Lightbulb,
                        contentDescription = null,
                        tint = LuxuryGoldDark,
                        modifier = Modifier.size(16.dp)
                    )
                    Text(
                        text = if (isRecipe) "RECIPE SUBMISSION" else "CULINARY TIP SUBMISSION",
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            fontWeight = FontWeight.Bold,
                            letterSpacing = 1.sp
                        )
                    )
                }

                OutlinedTextField(
                    value = title,
                    onValueChange = { title = it },
                    label = { Text("Submission Title *") },
                    placeholder = {
                        Text(
                            if (isRecipe) "e.g. Authentic Sicilian Truffle Risotto"
                            else "e.g. Repurposing Roasted Bones into Golden Jus"
                        )
                    },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )

                if (isRecipe) {
                    OutlinedTextField(
                        value = ingredients,
                        onValueChange = { ingredients = it },
                        label = { Text("Key Ingredients & Quantities *") },
                        placeholder = { Text("300g Carnaroli rice, 40g Black Truffle, 1L hot chicken stock...") },
                        minLines = 3,
                        maxLines = 6,
                        modifier = Modifier.fillMaxWidth()
                    )
                    OutlinedTextField(
                        value = procedure,
                        onValueChange = { procedure = it },
                        label = { Text("Step-by-Step Cooking Procedure *") },
                        placeholder = { Text("1. Toast rice gently in warm shallots...\n2. Ladle hot stock gradually for 18 minutes...") },
                        minLines = 4,
                        maxLines = 8,
                        modifier = Modifier.fillMaxWidth()
                    )
                } else {
                    OutlinedTextField(
                        value = tipContent,
                        onValueChange = { tipContent = it },
                        label = { Text("Culinary Technique & Tip Details *") },
                        placeholder = { Text("Explain the exact temperature, timing, and culinary reasoning behind your tip...") },
                        minLines = 5,
                        maxLines = 8,
                        modifier = Modifier.fillMaxWidth()
                    )
                }
            }
        }
    }
}

@Composable
fun CommunityVotingDialog(
    contest: ContestDto,
    entries: List<ContestEntryDto>,
    isLoading: Boolean,
    sortByVotes: Boolean,
    isAuthenticated: Boolean,
    feedbackMessage: String?,
    feedbackIsError: Boolean,
    onToggleSort: (orderByVotes: Boolean) -> Unit,
    onDismiss: () -> Unit,
    onOpenSubmit: (() -> Unit)?,
    onVote: (entryId: Int, guestEmail: String?) -> Unit
) {
    var guestEmail by remember { mutableStateOf("") }
    var localEmailError by remember { mutableStateOf<String?>(null) }

    val s = LocalAppStrings.current
    val totalVotes = remember(entries) { entries.sumOf { it.voteCount } }
    val isVotingOpen = isContestOpen(contest)

    ContestModalShell(
        eyebrow = "COMMUNITY ARENA · TASTING JURY",
        title = contest.title,
        onDismiss = onDismiss,
        footer = {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                if (isVotingOpen && onOpenSubmit != null) {
                    OutlinedButton(
                        onClick = onOpenSubmit,
                        modifier = Modifier.weight(1f).height(44.dp),
                        shape = RoundedCornerShape(8.dp),
                        border = BorderStroke(1.dp, LuxuryGoldDark)
                    ) {
                        Icon(Icons.Default.Add, contentDescription = null, tint = LuxuryGoldDark, modifier = Modifier.size(16.dp))
                        Spacer(modifier = Modifier.width(4.dp))
                        Text(s.enterContest, color = LuxuryCharcoal, fontWeight = FontWeight.Bold, fontSize = 13.sp)
                    }
                }
                Button(
                    onClick = onDismiss,
                    modifier = Modifier.weight(1f).height(44.dp),
                    shape = RoundedCornerShape(8.dp),
                    colors = ButtonDefaults.buttonColors(
                        containerColor = LuxuryCharcoal,
                        contentColor = LuxuryTextOnDark
                    )
                ) {
                    Text(s.closeArena, fontWeight = FontWeight.Bold, fontSize = 13.sp)
                }
            }
        }
    ) {
        // Contest Brief + Live Tally Stats
        ContestBriefCard(
            contest = contest,
            extraStats = "${entries.size} submissions · $totalVotes total votes"
        )

        // Sort Controls
        Row(
            modifier = Modifier.fillMaxWidth(),
            horizontalArrangement = Arrangement.spacedBy(8.dp),
            verticalAlignment = Alignment.CenterVertically
        ) {
            Text(
                text = "SORT:",
                style = MaterialTheme.typography.labelSmall.copy(
                    color = LuxuryInkSecondary,
                    fontWeight = FontWeight.Bold,
                    letterSpacing = 0.8.sp
                )
            )
            FilterChip(
                selected = sortByVotes,
                onClick = { if (!sortByVotes) onToggleSort(true) },
                label = { Text(s.sortMostVoted, fontSize = 12.sp, fontWeight = FontWeight.SemiBold) },
                colors = FilterChipDefaults.filterChipColors(
                    selectedContainerColor = LuxuryCharcoal,
                    selectedLabelColor = LuxuryGoldLight,
                    containerColor = LuxuryCardWhite,
                    labelColor = LuxuryInkPrimary
                )
            )
            FilterChip(
                selected = !sortByVotes,
                onClick = { if (sortByVotes) onToggleSort(false) },
                label = { Text(s.sortNewest, fontSize = 12.sp, fontWeight = FontWeight.SemiBold) },
                colors = FilterChipDefaults.filterChipColors(
                    selectedContainerColor = LuxuryCharcoal,
                    selectedLabelColor = LuxuryGoldLight,
                    containerColor = LuxuryCardWhite,
                    labelColor = LuxuryInkPrimary
                )
            )
        }

        if (!isAuthenticated) {
            Surface(
                color = LuxuryCardWhite,
                shape = RoundedCornerShape(10.dp),
                border = BorderStroke(1.dp, LuxuryBorderLight),
                modifier = Modifier.fillMaxWidth()
            ) {
                Column(
                    modifier = Modifier.padding(12.dp),
                    verticalArrangement = Arrangement.spacedBy(6.dp)
                ) {
                    Text(
                        text = "GUEST JURY EMAIL",
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            fontWeight = FontWeight.Bold,
                            letterSpacing = 0.9.sp
                        )
                    )
                    OutlinedTextField(
                        value = guestEmail,
                        onValueChange = { guestEmail = it; localEmailError = null },
                        label = { Text("Your Email to Cast Vote *") },
                        placeholder = { Text("voter@example.com") },
                        leadingIcon = { Icon(Icons.Default.Email, contentDescription = null, tint = LuxuryGoldDark) },
                        keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Email),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth()
                    )
                }
            }
        }

        val banner = localEmailError ?: feedbackMessage
        if (!banner.isNullOrBlank()) {
            ModalStatusBanner(
                text = banner,
                isError = localEmailError != null || feedbackIsError
            )
        }

        when {
            isLoading -> {
                Box(
                    modifier = Modifier.fillMaxWidth().padding(32.dp),
                    contentAlignment = Alignment.Center
                ) {
                    CircularProgressIndicator(color = LuxuryGoldDark)
                }
            }
            entries.isEmpty() -> {
                Surface(
                    color = LuxuryCardWhite,
                    shape = RoundedCornerShape(10.dp),
                    border = BorderStroke(1.dp, LuxuryBorderLight),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Column(
                        modifier = Modifier.padding(24.dp),
                        horizontalAlignment = Alignment.CenterHorizontally,
                        verticalArrangement = Arrangement.spacedBy(8.dp)
                    ) {
                        Icon(Icons.Default.EmojiEvents, contentDescription = null, tint = LuxuryGoldDark, modifier = Modifier.size(36.dp))
                        Text(
                            text = "No Submissions Yet",
                            style = MaterialTheme.typography.titleMedium.copy(
                                fontFamily = FontFamily.Serif,
                                fontWeight = FontWeight.Bold,
                                color = LuxuryInkPrimary
                            )
                        )
                        Text(
                            text = "Be the first culinarian to submit an entry and earn community votes!",
                            style = MaterialTheme.typography.bodySmall.copy(color = LuxuryInkSecondary)
                        )
                    }
                }
            }
            else -> {
                entries.forEachIndexed { idx, entry ->
                    ContestEntryVoteCard(
                        entry = entry,
                        rankIndex = idx,
                        isLeader = idx == 0 && sortByVotes && entry.voteCount > 0,
                        isVotingOpen = isVotingOpen,
                        canVoteNow = !entry.hasUserVoted && (isAuthenticated || guestEmail.isNotBlank()),
                        onVote = {
                            if (!isAuthenticated && !isValidEmail(guestEmail.trim())) {
                                localEmailError = "Please enter a valid email address above before voting."
                            } else {
                                localEmailError = null
                                onVote(entry.entryId, guestEmail.trim().ifBlank { null })
                            }
                        }
                    )
                }
            }
        }
    }
}

@Composable
private fun ContestEntryVoteCard(
    entry: ContestEntryDto,
    rankIndex: Int,
    isLeader: Boolean,
    isVotingOpen: Boolean,
    canVoteNow: Boolean,
    onVote: () -> Unit
) {
    val s = LocalAppStrings.current
    var expanded by remember(entry.entryId) { mutableStateOf(rankIndex == 0) }
    val hasContent = !entry.ingredients.isNullOrBlank() ||
        !entry.cookingProcedure.isNullOrBlank() ||
        !entry.tipContent.isNullOrBlank()

    Surface(
        color = LuxuryCardWhite,
        shape = RoundedCornerShape(10.dp),
        border = BorderStroke(
            width = if (entry.isWinner || isLeader) 1.5.dp else 1.dp,
            color = if (entry.isWinner || isLeader) LuxuryGold else LuxuryBorderLight
        ),
        shadowElevation = 2.dp,
        modifier = Modifier.fillMaxWidth()
    ) {
        Column(
            modifier = Modifier.padding(14.dp),
            verticalArrangement = Arrangement.spacedBy(10.dp)
        ) {
            // Top badge row
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.CenterVertically
            ) {
                Row(
                    horizontalArrangement = Arrangement.spacedBy(6.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    when {
                        entry.isWinner -> LuxuryBadge(text = "★ Champion Winner", isVip = true)
                        isLeader -> LuxuryBadge(text = "★ Leading Entry", isVip = true)
                        else -> Text(
                            text = "ENTRY #${rankIndex + 1}",
                            style = MaterialTheme.typography.labelSmall.copy(
                                color = LuxuryGoldDark,
                                fontWeight = FontWeight.Bold,
                                letterSpacing = 0.8.sp
                            )
                        )
                    }
                }

                Surface(
                    color = LuxuryCanvasSecondary,
                    shape = RoundedCornerShape(4.dp)
                ) {
                    Text(
                        text = if (entry.isGuest) "Guest Chef" else "VIP Member",
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryInkSecondary,
                            fontSize = 10.sp,
                            fontWeight = FontWeight.SemiBold
                        ),
                        modifier = Modifier.padding(horizontal = 8.dp, vertical = 3.dp)
                    )
                }
            }

            // Title & Author
            Column(verticalArrangement = Arrangement.spacedBy(3.dp)) {
                Text(
                    text = entry.title,
                    style = MaterialTheme.typography.titleMedium.copy(
                        fontFamily = FontFamily.Serif,
                        color = LuxuryInkPrimary,
                        fontWeight = FontWeight.Bold
                    )
                )
                val dateLabel = formatShortDate(entry.submittedAt)
                Text(
                    text = buildString {
                        append("By ${entry.displayAuthor}")
                        if (dateLabel != null) append("  ·  Submitted $dateLabel")
                    },
                    style = MaterialTheme.typography.bodySmall.copy(color = LuxuryInkSecondary)
                )
            }

            // Dish / Tip Content
            if (hasContent) {
                Surface(
                    color = LuxuryAlabaster,
                    shape = RoundedCornerShape(8.dp),
                    border = BorderStroke(1.dp, LuxuryBorderLight),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Column(
                        modifier = Modifier.padding(12.dp),
                        verticalArrangement = Arrangement.spacedBy(8.dp)
                    ) {
                        if (!entry.ingredients.isNullOrBlank()) {
                            EntryDetailBlock(
                                label = "KEY INGREDIENTS",
                                body = entry.ingredients,
                                maxLines = if (expanded) Int.MAX_VALUE else 3
                            )
                        }
                        if (!entry.cookingProcedure.isNullOrBlank()) {
                            EntryDetailBlock(
                                label = "COOKING METHOD",
                                body = entry.cookingProcedure,
                                maxLines = if (expanded) Int.MAX_VALUE else 4
                            )
                        }
                        if (!entry.tipContent.isNullOrBlank()) {
                            EntryDetailBlock(
                                label = "CULINARY TIP",
                                body = entry.tipContent,
                                maxLines = if (expanded) Int.MAX_VALUE else 4
                            )
                        }

                        TextButton(
                            onClick = { expanded = !expanded },
                            contentPadding = PaddingValues(0.dp),
                            modifier = Modifier.height(28.dp)
                        ) {
                            Text(
                                text = if (expanded) s.showLess else s.readFullEntry,
                                style = MaterialTheme.typography.labelSmall.copy(
                                    color = LuxuryGoldDark,
                                    fontWeight = FontWeight.Bold
                                )
                            )
                        }
                    }
                }
            }

            HorizontalDivider(color = LuxuryBorderLight)

            // Vote footer
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.CenterVertically
            ) {
                Row(
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.spacedBy(6.dp)
                ) {
                    Icon(
                        imageVector = Icons.Default.Favorite,
                        contentDescription = null,
                        tint = LuxuryGoldDark,
                        modifier = Modifier.size(18.dp)
                    )
                    Text(
                        text = "${entry.voteCount}",
                        style = MaterialTheme.typography.titleMedium.copy(
                            fontWeight = FontWeight.Bold,
                            color = LuxuryInkPrimary
                        )
                    )
                    Text(
                        text = if (entry.voteCount == 1) "vote" else "votes",
                        style = MaterialTheme.typography.bodySmall.copy(color = LuxuryInkSecondary)
                    )
                }

                Button(
                    onClick = onVote,
                    enabled = isVotingOpen && canVoteNow,
                    shape = RoundedCornerShape(6.dp),
                    contentPadding = PaddingValues(horizontal = 14.dp, vertical = 8.dp),
                    colors = ButtonDefaults.buttonColors(
                        containerColor = if (entry.hasUserVoted) LuxurySuccess else LuxuryCharcoal,
                        contentColor = LuxuryTextOnDark
                    )
                ) {
                    Icon(
                        imageVector = if (entry.hasUserVoted) Icons.Default.Check else Icons.Default.ThumbUp,
                        contentDescription = null,
                        tint = if (entry.hasUserVoted) LuxuryCardWhite else LuxuryGoldLight,
                        modifier = Modifier.size(15.dp)
                    )
                    Spacer(modifier = Modifier.width(6.dp))
                    Text(
                        text = when {
                            entry.hasUserVoted -> s.votedLabel
                            !isVotingOpen -> s.closedLabel
                            else -> s.voteEntry
                        },
                        fontSize = 12.sp,
                        fontWeight = FontWeight.Bold
                    )
                }
            }
        }
    }
}

@Composable
private fun EntryDetailBlock(
    label: String,
    body: String,
    maxLines: Int
) {
    Column(verticalArrangement = Arrangement.spacedBy(2.dp)) {
        Text(
            text = label,
            style = MaterialTheme.typography.labelSmall.copy(
                color = LuxuryGoldDark,
                fontWeight = FontWeight.Bold,
                fontSize = 10.sp,
                letterSpacing = 0.8.sp
            )
        )
        Text(
            text = body,
            style = MaterialTheme.typography.bodySmall.copy(
                color = LuxuryInkPrimary,
                lineHeight = 19.sp
            ),
            maxLines = maxLines,
            overflow = TextOverflow.Ellipsis
        )
    }
}

@Composable
private fun ContestBriefCard(
    contest: ContestDto,
    extraStats: String? = null
) {
    val startLabel = formatShortDate(contest.startDate)
    val endLabel = formatShortDate(contest.endDate)
    val dateRange = when {
        startLabel != null && endLabel != null -> "$startLabel – $endLabel"
        endLabel != null -> "Ends $endLabel"
        else -> null
    }

    Surface(
        color = LuxuryGoldSoftBg,
        shape = RoundedCornerShape(10.dp),
        border = BorderStroke(1.dp, LuxuryGold.copy(alpha = 0.65f)),
        modifier = Modifier.fillMaxWidth()
    ) {
        Column(
            modifier = Modifier.padding(14.dp),
            verticalArrangement = Arrangement.spacedBy(8.dp)
        ) {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.CenterVertically
            ) {
                LuxuryBadge(
                    text = if (contest.contestType.equals("TIP", ignoreCase = true)) "Tip Contest" else "Recipe Contest",
                    isVip = true
                )
                Text(
                    text = if (contest.isActive) "OPEN FOR ENTRIES" else "CLOSED",
                    style = MaterialTheme.typography.labelSmall.copy(
                        color = if (contest.isActive) LuxurySuccess else LuxuryTextMuted,
                        fontWeight = FontWeight.Bold,
                        fontSize = 10.sp
                    )
                )
            }

            if (contest.description.isNotBlank()) {
                Text(
                    text = contest.description,
                    style = MaterialTheme.typography.bodySmall.copy(
                        color = LuxuryInkPrimary,
                        lineHeight = 19.sp
                    )
                )
            }

            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.spacedBy(12.dp),
                verticalAlignment = Alignment.CenterVertically
            ) {
                Text(
                    text = "Host: ${contest.creatorName?.ifBlank { "Chef James Thew" } ?: "Chef James Thew"}",
                    style = MaterialTheme.typography.labelSmall.copy(color = LuxuryInkSecondary)
                )
                if (dateRange != null) {
                    Text(
                        text = "·  $dateRange",
                        style = MaterialTheme.typography.labelSmall.copy(color = LuxuryInkSecondary)
                    )
                }
            }

            Text(
                text = extraStats ?: "${contest.entryCount} community entries submitted",
                style = MaterialTheme.typography.labelSmall.copy(
                    color = LuxuryGoldDark,
                    fontWeight = FontWeight.Bold
                )
            )
        }
    }
}

@Composable
private fun ModalStatusBanner(text: String, isError: Boolean) {
    Surface(
        color = if (isError) LuxuryError.copy(alpha = 0.1f) else LuxurySuccess.copy(alpha = 0.12f),
        shape = RoundedCornerShape(8.dp),
        border = BorderStroke(1.dp, if (isError) LuxuryError else LuxurySuccess),
        modifier = Modifier.fillMaxWidth()
    ) {
        Text(
            text = text,
            style = MaterialTheme.typography.bodySmall.copy(
                color = if (isError) LuxuryError else LuxurySuccess,
                fontWeight = FontWeight.Medium
            ),
            modifier = Modifier.padding(12.dp)
        )
    }
}

@Composable
internal fun ContestModalShell(
    eyebrow: String,
    title: String,
    onDismiss: () -> Unit,
    footer: @Composable () -> Unit,
    content: @Composable ColumnScope.() -> Unit
) {
    Dialog(
        onDismissRequest = onDismiss,
        properties = DialogProperties(usePlatformDefaultWidth = false)
    ) {
        Surface(
            modifier = Modifier
                .fillMaxWidth(0.94f)
                .fillMaxHeight(0.88f),
            shape = RoundedCornerShape(14.dp),
            color = LuxuryAlabaster,
            border = BorderStroke(1.dp, LuxuryGold.copy(alpha = 0.7f)),
            shadowElevation = 12.dp
        ) {
            Column(modifier = Modifier.fillMaxSize()) {
                // Charcoal + Gold Header
                Row(
                    modifier = Modifier
                        .fillMaxWidth()
                        .background(LuxuryCharcoal)
                        .padding(horizontal = 16.dp, vertical = 14.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Column(modifier = Modifier.weight(1f)) {
                        Text(
                            text = eyebrow,
                            style = MaterialTheme.typography.labelSmall.copy(
                                color = LuxuryGoldLight,
                                fontWeight = FontWeight.Bold,
                                letterSpacing = 1.1.sp,
                                fontSize = 10.sp
                            )
                        )
                        Spacer(modifier = Modifier.height(2.dp))
                        Text(
                            text = title,
                            style = MaterialTheme.typography.titleMedium.copy(
                                fontFamily = FontFamily.Serif,
                                color = LuxuryTextOnDark,
                                fontWeight = FontWeight.Bold
                            ),
                            maxLines = 2,
                            overflow = TextOverflow.Ellipsis
                        )
                    }
                    IconButton(onClick = onDismiss) {
                        Icon(Icons.Default.Close, contentDescription = "Close", tint = LuxuryTextOnDark)
                    }
                }

                HorizontalDivider(color = LuxuryGold, thickness = 1.dp)

                // Scrollable Body
                Column(
                    modifier = Modifier
                        .weight(1f)
                        .verticalScroll(rememberScrollState())
                        .padding(14.dp),
                    verticalArrangement = Arrangement.spacedBy(12.dp),
                    content = content
                )

                HorizontalDivider(color = LuxuryBorderLight)

                // Footer
                Box(
                    modifier = Modifier
                        .fillMaxWidth()
                        .background(LuxuryCardWhite)
                        .padding(horizontal = 14.dp, vertical = 12.dp)
                ) {
                    footer()
                }
            }
        }
    }
}

private val DATE_OUT_FORMAT: DateTimeFormatter =
    DateTimeFormatter.ofPattern("dd MMM yyyy", Locale.ENGLISH)

internal fun formatShortDate(iso: String?): String? {
    val raw = iso?.takeIf { it.length >= 10 }?.substring(0, 10) ?: return null
    return try {
        LocalDate.parse(raw).format(DATE_OUT_FORMAT)
    } catch (_: Exception) {
        raw
    }
}

private fun isContestOpen(contest: ContestDto): Boolean {
    if (!contest.isActive) return false
    val raw = contest.endDate?.takeIf { it.length >= 10 } ?: return true
    return try {
        val end = LocalDateTime.parse(raw.take(19))
        !end.isBefore(LocalDateTime.now())
    } catch (_: Exception) {
        try {
            !LocalDate.parse(raw.substring(0, 10)).isBefore(LocalDate.now())
        } catch (_: Exception) {
            true
        }
    }
}

private fun isValidEmail(email: String): Boolean =
    android.util.Patterns.EMAIL_ADDRESS.matcher(email).matches()
