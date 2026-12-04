package com.jamesthew.culinary.presentation.account

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material.icons.filled.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.RenewSubscriptionRequest
import com.jamesthew.culinary.presentation.common.LuxuryBadge
import com.jamesthew.culinary.presentation.common.LuxuryButton
import com.jamesthew.culinary.presentation.common.LuxuryCard
import com.jamesthew.culinary.presentation.common.LuxuryTopBar

@Composable
fun RenewVipScreen(
    viewModel: AccountSettingsViewModel,
    onBack: () -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()
    val profile = uiState.userProfile

    var plan by remember { mutableStateOf("YEARLY") }
    var holder by remember { mutableStateOf("") }
    var number by remember { mutableStateOf("") }
    var expiry by remember { mutableStateOf("12/28") }
    var cvv by remember { mutableStateOf("") }

    LaunchedEffect(profile) {
        if (profile != null && holder.isBlank()) {
            holder = profile.fullName
        }
    }

    val isFormValid = holder.isNotBlank() &&
        number.trim().length >= 12 &&
        expiry.trim().length >= 4 &&
        cvv.trim().length >= 3

    Scaffold(
        containerColor = LuxuryAlabaster,
        topBar = {
            LuxuryTopBar(
                title = "Renew VIP Membership",
                subtitle = "ATELIER SUBSCRIPTION & BILLING",
                navigationIcon = {
                    IconButton(onClick = onBack) {
                        Icon(
                            imageVector = Icons.AutoMirrored.Filled.ArrowBack,
                            contentDescription = "Back",
                            tint = LuxuryTextOnDark
                        )
                    }
                }
            )
        }
    ) { paddingValues ->
        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
                .verticalScroll(rememberScrollState())
                .padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(16.dp)
        ) {
            // Current VIP Pass Summary
            Surface(
                modifier = Modifier.fillMaxWidth(),
                shape = RoundedCornerShape(10.dp),
                color = LuxuryCharcoal,
                border = BorderStroke(1.dp, LuxuryGold)
            ) {
                Column(modifier = Modifier.padding(20.dp), verticalArrangement = Arrangement.spacedBy(10.dp)) {
                    Row(
                        modifier = Modifier.fillMaxWidth(),
                        horizontalArrangement = Arrangement.SpaceBetween,
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Text(
                            text = "CURRENT ATELIER PASS",
                            style = MaterialTheme.typography.labelSmall.copy(
                                color = LuxuryGoldLight,
                                letterSpacing = 1.4.sp,
                                fontWeight = FontWeight.Bold
                            )
                        )
                        LuxuryBadge(
                            text = profile?.subscriptionPlan ?: "VIP",
                            isVip = true
                        )
                    }
                    Text(
                        text = profile?.fullName?.ifBlank { "VIP Member" } ?: "VIP Member",
                        style = MaterialTheme.typography.headlineSmall.copy(
                            fontFamily = FontFamily.Serif,
                            color = LuxuryTextOnDark,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    HorizontalDivider(color = LuxuryBorder)
                    VipPerkItem("Full access to Chef James Thew's exclusive VIP recipes & tips")
                    VipPerkItem("Hands-free Cooking Mode with integrated kitchen timer")
                    VipPerkItem("Publish personal recipes in Culinary Studio & instant alerts")
                }
            }

            // Status Banners
            uiState.successMessage?.let { msg ->
                Surface(
                    color = LuxurySuccessBg,
                    shape = RoundedCornerShape(8.dp),
                    border = BorderStroke(1.dp, LuxurySuccess.copy(alpha = 0.4f)),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Row(
                        modifier = Modifier.padding(12.dp),
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Icon(Icons.Default.CheckCircle, contentDescription = null, tint = LuxurySuccess, modifier = Modifier.size(20.dp))
                        Spacer(modifier = Modifier.width(8.dp))
                        Text(msg, color = LuxurySuccess, style = MaterialTheme.typography.bodyMedium, fontWeight = FontWeight.Medium)
                    }
                }
            }

            uiState.errorMessage?.let { msg ->
                Surface(
                    color = LuxuryErrorBg,
                    shape = RoundedCornerShape(8.dp),
                    border = BorderStroke(1.dp, LuxuryError.copy(alpha = 0.4f)),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Row(
                        modifier = Modifier.padding(12.dp),
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Icon(Icons.Default.ErrorOutline, contentDescription = null, tint = LuxuryError, modifier = Modifier.size(20.dp))
                        Spacer(modifier = Modifier.width(8.dp))
                        Text(msg, color = LuxuryError, style = MaterialTheme.typography.bodyMedium, fontWeight = FontWeight.Medium)
                    }
                }
            }

            // Section I: Plan Selection
            LuxuryCard {
                Column(
                    modifier = Modifier.padding(18.dp),
                    verticalArrangement = Arrangement.spacedBy(12.dp)
                ) {
                    Text(
                        text = "I · SELECT SUBSCRIPTION TIER",
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            letterSpacing = 1.4.sp,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    Row(
                        modifier = Modifier.fillMaxWidth(),
                        horizontalArrangement = Arrangement.spacedBy(10.dp)
                    ) {
                        VipPlanCard(
                            title = "Monthly",
                            price = "$10 / mo",
                            subtitle = "Flexible billing",
                            selected = plan == "MONTHLY",
                            onClick = { plan = "MONTHLY" },
                            modifier = Modifier.weight(1f)
                        )
                        VipPlanCard(
                            title = "Annual VIP",
                            price = "$100 / yr",
                            subtitle = "Save 17% · Best",
                            selected = plan == "YEARLY",
                            onClick = { plan = "YEARLY" },
                            modifier = Modifier.weight(1f)
                        )
                    }
                }
            }

            // Section II: Payment Details
            LuxuryCard {
                Column(
                    modifier = Modifier.padding(18.dp),
                    verticalArrangement = Arrangement.spacedBy(12.dp)
                ) {
                    Row(
                        modifier = Modifier.fillMaxWidth(),
                        horizontalArrangement = Arrangement.SpaceBetween,
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Text(
                            text = "II · PAYMENT DETAILS",
                            style = MaterialTheme.typography.labelSmall.copy(
                                color = LuxuryGoldDark,
                                letterSpacing = 1.4.sp,
                                fontWeight = FontWeight.Bold
                            )
                        )
                        Row(verticalAlignment = Alignment.CenterVertically) {
                            Icon(Icons.Default.Lock, contentDescription = null, tint = LuxuryGoldDark, modifier = Modifier.size(14.dp))
                            Spacer(modifier = Modifier.width(4.dp))
                            Text(
                                text = "PCI-DSS",
                                style = MaterialTheme.typography.labelSmall.copy(color = LuxuryTextMuted)
                            )
                        }
                    }

                    OutlinedTextField(
                        value = holder,
                        onValueChange = { holder = it },
                        label = { Text("Cardholder Name *") },
                        leadingIcon = { Icon(Icons.Default.PersonOutline, contentDescription = null, tint = LuxuryGoldDark) },
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth(),
                        colors = renewFieldColors()
                    )
                    OutlinedTextField(
                        value = number,
                        onValueChange = { if (it.length <= 19) number = it },
                        label = { Text("Card Number (16 digits) *") },
                        leadingIcon = { Icon(Icons.Default.CreditCard, contentDescription = null, tint = LuxuryGoldDark) },
                        keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth(),
                        colors = renewFieldColors()
                    )
                    Row(
                        modifier = Modifier.fillMaxWidth(),
                        horizontalArrangement = Arrangement.spacedBy(10.dp)
                    ) {
                        OutlinedTextField(
                            value = expiry,
                            onValueChange = { if (it.length <= 5) expiry = it },
                            label = { Text("MM/YY *") },
                            leadingIcon = { Icon(Icons.Default.DateRange, contentDescription = null, tint = LuxuryGoldDark) },
                            singleLine = true,
                            modifier = Modifier.weight(1f),
                            colors = renewFieldColors()
                        )
                        OutlinedTextField(
                            value = cvv,
                            onValueChange = { if (it.length <= 4) cvv = it },
                            label = { Text("CVV *") },
                            leadingIcon = { Icon(Icons.Default.Security, contentDescription = null, tint = LuxuryGoldDark) },
                            keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.NumberPassword),
                            singleLine = true,
                            modifier = Modifier.weight(1f),
                            colors = renewFieldColors()
                        )
                    }
                }
            }

            LuxuryButton(
                text = if (plan == "YEARLY") "Renew Annual VIP ($100)" else "Renew Monthly VIP ($10)",
                isLoading = uiState.isRenewingVip,
                enabled = isFormValid,
                onClick = {
                    viewModel.renewSubscription(
                        RenewSubscriptionRequest(
                            planType = plan,
                            cardHolderName = holder.trim(),
                            cardNumber = number.trim(),
                            expiryDate = expiry.trim(),
                            cvv = cvv.trim()
                        )
                    ) {
                        number = ""
                        cvv = ""
                    }
                }
            )
        }
    }
}

@Composable
private fun VipPerkItem(text: String) {
    Row(verticalAlignment = Alignment.CenterVertically) {
        Icon(
            imageVector = Icons.Default.Check,
            contentDescription = null,
            tint = LuxuryGoldLight,
            modifier = Modifier.size(16.dp)
        )
        Spacer(modifier = Modifier.width(8.dp))
        Text(
            text = text,
            style = MaterialTheme.typography.bodySmall.copy(color = LuxuryTextMutedOnDark)
        )
    }
}

@Composable
private fun VipPlanCard(
    title: String,
    price: String,
    subtitle: String,
    selected: Boolean,
    onClick: () -> Unit,
    modifier: Modifier = Modifier
) {
    Surface(
        onClick = onClick,
        modifier = modifier,
        shape = RoundedCornerShape(8.dp),
        color = if (selected) LuxuryGoldSoftBg else LuxuryAlabaster,
        border = BorderStroke(
            width = if (selected) 2.dp else 1.dp,
            color = if (selected) LuxuryGold else LuxuryBorderLight
        )
    ) {
        Column(
            modifier = Modifier.padding(14.dp),
            verticalArrangement = Arrangement.spacedBy(4.dp)
        ) {
            Text(
                text = title,
                style = MaterialTheme.typography.labelLarge.copy(
                    color = LuxuryInkPrimary,
                    fontWeight = FontWeight.Bold
                )
            )
            Text(
                text = price,
                style = MaterialTheme.typography.titleMedium.copy(
                    fontFamily = FontFamily.Serif,
                    color = LuxuryGoldDark,
                    fontWeight = FontWeight.Bold
                )
            )
            Text(
                text = subtitle,
                style = MaterialTheme.typography.labelSmall.copy(color = LuxuryInkSecondary)
            )
        }
    }
}

@Composable
private fun renewFieldColors() = OutlinedTextFieldDefaults.colors(
    focusedBorderColor = LuxuryGoldDark,
    unfocusedBorderColor = LuxuryBorderLight,
    focusedLabelColor = LuxuryGoldDark,
    cursorColor = LuxuryGoldDark,
    focusedTextColor = LuxuryInkPrimary,
    unfocusedTextColor = LuxuryInkPrimary
)
