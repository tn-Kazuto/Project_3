package com.jamesthew.culinary.presentation.community

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.itemsIndexed
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material.icons.filled.ExpandLess
import androidx.compose.material.icons.filled.ExpandMore
import androidx.compose.material.icons.filled.Search
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.presentation.common.LuxuryButton
import com.jamesthew.culinary.presentation.common.LuxuryCard
import com.jamesthew.culinary.presentation.common.LuxuryTopBar

@Composable
fun FaqScreen(
    viewModel: CommunityViewModel,
    onBack: () -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()
    var search by remember { mutableStateOf("") }
    var expandedIndex by remember { mutableStateOf(0) }

    LaunchedEffect(Unit) {
        viewModel.loadFaqs()
    }

    val filtered = remember(uiState.faqs, search) {
        if (search.isBlank()) uiState.faqs
        else uiState.faqs.filter {
            it.question.contains(search, ignoreCase = true) ||
                it.answer.contains(search, ignoreCase = true)
        }
    }

    Scaffold(
        topBar = {
            LuxuryTopBar(
                title = "Frequently Asked Questions",
                subtitle = "VII · INQUIRIES & GUIDANCE",
                navigationIcon = {
                    IconButton(onClick = onBack) {
                        Icon(Icons.AutoMirrored.Filled.ArrowBack, contentDescription = "Back", tint = LuxuryTextOnDark)
                    }
                }
            )
        },
        containerColor = LuxuryAlabaster
    ) { paddingValues ->
        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
                .padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(12.dp)
        ) {
            OutlinedTextField(
                value = search,
                onValueChange = { search = it },
                placeholder = { Text("Search FAQs (subscription, contests, recipes...)") },
                leadingIcon = { Icon(Icons.Default.Search, contentDescription = null, tint = LuxuryGoldDark) },
                singleLine = true,
                modifier = Modifier.fillMaxWidth(),
                shape = RoundedCornerShape(8.dp)
            )

            if (uiState.isLoading) {
                Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                    CircularProgressIndicator(color = LuxuryGoldDark)
                }
            } else if (filtered.isEmpty()) {
                Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                    Text("No FAQs match your search.", color = LuxuryInkSecondary)
                }
            } else {
                LazyColumn(verticalArrangement = Arrangement.spacedBy(10.dp)) {
                    itemsIndexed(filtered, key = { _, item -> item.faqId }) { index, faq ->
                        val isOpen = expandedIndex == index
                        LuxuryCard(onClick = { expandedIndex = if (isOpen) -1 else index }) {
                            Column(modifier = Modifier.padding(16.dp)) {
                                Row(
                                    modifier = Modifier.fillMaxWidth(),
                                    verticalAlignment = Alignment.CenterVertically,
                                    horizontalArrangement = Arrangement.SpaceBetween
                                ) {
                                    Text(
                                        text = faq.question,
                                        modifier = Modifier.weight(1f),
                                        style = MaterialTheme.typography.titleSmall.copy(
                                            fontFamily = FontFamily.Serif,
                                            color = LuxuryInkPrimary,
                                            fontWeight = FontWeight.Bold
                                        )
                                    )
                                    Icon(
                                        imageVector = if (isOpen) Icons.Default.ExpandLess else Icons.Default.ExpandMore,
                                        contentDescription = null,
                                        tint = LuxuryGoldDark
                                    )
                                }
                                if (isOpen) {
                                    HorizontalDivider(
                                        modifier = Modifier.padding(vertical = 10.dp),
                                        color = LuxuryBorderLight
                                    )
                                    Text(
                                        text = faq.answer,
                                        style = MaterialTheme.typography.bodyMedium.copy(
                                            color = LuxuryInkSecondary,
                                            lineHeight = 22.sp
                                        )
                                    )
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}

@Composable
fun FeedbackScreen(
    viewModel: CommunityViewModel,
    onBack: () -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()
    var name by remember { mutableStateOf("") }
    var email by remember { mutableStateOf("") }
    var message by remember { mutableStateOf("") }

    LaunchedEffect(Unit) {
        viewModel.checkAuth()
    }

    Scaffold(
        topBar = {
            LuxuryTopBar(
                title = "Platform Feedback",
                subtitle = "VI · VOICES & SUGGESTIONS",
                navigationIcon = {
                    IconButton(onClick = onBack) {
                        Icon(Icons.AutoMirrored.Filled.ArrowBack, contentDescription = "Back", tint = LuxuryTextOnDark)
                    }
                }
            )
        },
        containerColor = LuxuryAlabaster
    ) { paddingValues ->
        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
                .verticalScroll(rememberScrollState())
                .padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(14.dp)
        ) {
            uiState.feedbackSuccess?.let { msg ->
                Surface(
                    color = LuxurySuccessBg,
                    shape = RoundedCornerShape(6.dp),
                    border = BorderStroke(1.dp, LuxurySuccess),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Text(msg, color = LuxurySuccess, modifier = Modifier.padding(12.dp))
                }
            }
            uiState.error?.let { msg ->
                Surface(
                    color = LuxuryErrorBg,
                    shape = RoundedCornerShape(6.dp),
                    border = BorderStroke(1.dp, LuxuryError),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Text(msg, color = LuxuryError, modifier = Modifier.padding(12.dp))
                }
            }

            LuxuryCard {
                Column(
                    modifier = Modifier.padding(16.dp),
                    verticalArrangement = Arrangement.spacedBy(12.dp)
                ) {
                    Text(
                        text = "Share your suggestions with Chef James Thew",
                        style = MaterialTheme.typography.titleMedium.copy(
                            fontFamily = FontFamily.Serif,
                            color = LuxuryInkPrimary,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    if (!uiState.isAuthenticated) {
                        OutlinedTextField(
                            value = name,
                            onValueChange = { name = it },
                            label = { Text("Your Name *") },
                            singleLine = true,
                            modifier = Modifier.fillMaxWidth()
                        )
                        OutlinedTextField(
                            value = email,
                            onValueChange = { email = it },
                            label = { Text("Your Email *") },
                            singleLine = true,
                            modifier = Modifier.fillMaxWidth()
                        )
                    }
                    OutlinedTextField(
                        value = message,
                        onValueChange = { message = it },
                        label = { Text("Your Feedback or Suggestion *") },
                        minLines = 4,
                        modifier = Modifier.fillMaxWidth()
                    )
                    LuxuryButton(
                        text = "Submit Feedback",
                        isLoading = uiState.isSubmittingFeedback,
                        onClick = {
                            viewModel.submitGeneralFeedback(name, email, message)
                            message = ""
                        }
                    )
                }
            }
        }
    }
}

@Composable
fun AdminHubScreen(
    viewModel: CommunityViewModel,
    onBack: () -> Unit,
    onOpenStudio: () -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()

    LaunchedEffect(Unit) {
        viewModel.loadAdminRevenue()
    }

    Scaffold(
        topBar = {
            LuxuryTopBar(
                title = "Admin Executive Hub",
                subtitle = "REVENUE & CONTENT CONTROL",
                navigationIcon = {
                    IconButton(onClick = onBack) {
                        Icon(Icons.AutoMirrored.Filled.ArrowBack, contentDescription = "Back", tint = LuxuryTextOnDark)
                    }
                }
            )
        },
        containerColor = LuxuryAlabaster
    ) { paddingValues ->
        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
                .verticalScroll(rememberScrollState())
                .padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(14.dp)
        ) {
            if (uiState.isLoading) {
                Box(modifier = Modifier.fillMaxWidth().padding(32.dp), contentAlignment = Alignment.Center) {
                    CircularProgressIndicator(color = LuxuryGoldDark)
                }
            } else {
                val stats = uiState.revenueStats
                Surface(
                    color = LuxuryCharcoal,
                    shape = RoundedCornerShape(10.dp),
                    border = BorderStroke(1.dp, LuxuryGold),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Column(modifier = Modifier.padding(20.dp), verticalArrangement = Arrangement.spacedBy(8.dp)) {
                        Text(
                            text = "TOTAL SUBSCRIPTION REVENUE",
                            style = MaterialTheme.typography.labelSmall.copy(
                                color = LuxuryGoldLight,
                                letterSpacing = 1.4.sp
                            )
                        )
                        Text(
                            text = "$${String.format("%.2f", stats?.totalRevenue ?: 0.0)}",
                            style = MaterialTheme.typography.displayLarge.copy(
                                fontFamily = FontFamily.Serif,
                                color = LuxuryTextOnDark,
                                fontWeight = FontWeight.Bold
                            )
                        )
                        HorizontalDivider(color = LuxuryBorder)
                        Row(
                            modifier = Modifier.fillMaxWidth(),
                            horizontalArrangement = Arrangement.SpaceBetween
                        ) {
                            KpiStat("Total Users", (stats?.totalUsers ?: 0).toString())
                            KpiStat("Active VIP", (stats?.activeSubscribers ?: 0).toString())
                            KpiStat("Yearly", (stats?.yearlySubscribers ?: 0).toString())
                        }
                    }
                }
            }

            LuxuryCard {
                Column(
                    modifier = Modifier.padding(16.dp),
                    verticalArrangement = Arrangement.spacedBy(10.dp)
                ) {
                    Text(
                        text = "Executive Actions",
                        style = MaterialTheme.typography.titleMedium.copy(
                            fontFamily = FontFamily.Serif,
                            color = LuxuryInkPrimary,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    Text(
                        text = "Publish a new Chef recipe or tip directly from mobile. Paid VIP subscribers are notified automatically via RabbitMQ Fanout Pub/Sub.",
                        style = MaterialTheme.typography.bodySmall,
                        color = LuxuryInkSecondary
                    )
                    LuxuryButton(
                        text = "Open Culinary Studio (Publish)",
                        onClick = onOpenStudio
                    )
                }
            }
        }
    }
}

@Composable
private fun KpiStat(label: String, value: String) {
    Column {
        Text(label, style = MaterialTheme.typography.labelSmall, color = LuxuryTextMutedOnDark)
        Text(
            value,
            style = MaterialTheme.typography.titleLarge.copy(
                color = LuxuryGoldLight,
                fontWeight = FontWeight.Bold
            )
        )
    }
}
