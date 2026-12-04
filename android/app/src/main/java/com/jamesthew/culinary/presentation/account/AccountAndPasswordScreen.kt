package com.jamesthew.culinary.presentation.account

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.CircleShape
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
import androidx.compose.ui.draw.clip
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.text.input.VisualTransformation
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.presentation.common.LuxuryBadge
import com.jamesthew.culinary.presentation.common.LuxuryButton
import com.jamesthew.culinary.presentation.common.LuxuryCard
import com.jamesthew.culinary.presentation.common.LuxuryTopBar

@Composable
fun AccountAndPasswordScreen(
    viewModel: AccountSettingsViewModel,
    onBack: () -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()
    val profile = uiState.userProfile

    var fullName by remember { mutableStateOf("") }
    var phone by remember { mutableStateOf("") }
    var profileInitialized by remember { mutableStateOf(false) }

    var currentPassword by remember { mutableStateOf("") }
    var newPassword by remember { mutableStateOf("") }
    var confirmPassword by remember { mutableStateOf("") }
    var showCurrentPwd by remember { mutableStateOf(false) }
    var showNewPwd by remember { mutableStateOf(false) }
    var showConfirmPwd by remember { mutableStateOf(false) }

    LaunchedEffect(profile) {
        if (profile != null && !profileInitialized) {
            fullName = profile.fullName
            phone = profile.phone.orEmpty()
            profileInitialized = true
        }
    }

    val passwordsMatch = confirmPassword.isEmpty() || newPassword == confirmPassword
    val canUpdatePassword = currentPassword.isNotBlank() &&
        newPassword.length >= 6 &&
        newPassword == confirmPassword

    Scaffold(
        containerColor = LuxuryAlabaster,
        topBar = {
            LuxuryTopBar(
                title = "Account & Password",
                subtitle = "PROFILE & SECURITY",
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
            // Identity Summary Card
            Surface(
                modifier = Modifier.fillMaxWidth(),
                shape = RoundedCornerShape(10.dp),
                color = LuxuryCharcoal,
                border = BorderStroke(1.dp, LuxuryGold)
            ) {
                Row(
                    modifier = Modifier.padding(18.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Box(
                        modifier = Modifier
                            .size(52.dp)
                            .clip(CircleShape)
                            .background(LuxuryGold),
                        contentAlignment = Alignment.Center
                    ) {
                        Text(
                            text = (profile?.fullName?.firstOrNull() ?: 'M').uppercaseChar().toString(),
                            style = MaterialTheme.typography.titleLarge.copy(
                                fontFamily = FontFamily.Serif,
                                color = LuxuryCharcoal,
                                fontWeight = FontWeight.Bold
                            )
                        )
                    }
                    Spacer(modifier = Modifier.width(14.dp))
                    Column(modifier = Modifier.weight(1f)) {
                        Text(
                            text = profile?.fullName?.ifBlank { "Member" } ?: "Loading...",
                            style = MaterialTheme.typography.titleMedium.copy(
                                fontFamily = FontFamily.Serif,
                                color = LuxuryTextOnDark,
                                fontWeight = FontWeight.Bold
                            )
                        )
                        if (!profile?.email.isNullOrBlank()) {
                            Text(
                                text = profile?.email.orEmpty(),
                                style = MaterialTheme.typography.bodySmall.copy(color = LuxuryTextMutedOnDark)
                            )
                        }
                        if (!profile?.username.isNullOrBlank()) {
                            Text(
                                text = "@${profile?.username}",
                                style = MaterialTheme.typography.labelSmall.copy(color = LuxuryGoldLight)
                            )
                        }
                    }
                    LuxuryBadge(
                        text = profile?.subscriptionPlan ?: profile?.role ?: "MEMBER",
                        isVip = true
                    )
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

            // Section I: Personal Profile
            LuxuryCard {
                Column(
                    modifier = Modifier.padding(18.dp),
                    verticalArrangement = Arrangement.spacedBy(12.dp)
                ) {
                    Text(
                        text = "I · PERSONAL PROFILE",
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            letterSpacing = 1.4.sp,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    OutlinedTextField(
                        value = fullName,
                        onValueChange = { fullName = it },
                        label = { Text("Full Name *") },
                        leadingIcon = { Icon(Icons.Default.PersonOutline, contentDescription = null, tint = LuxuryGoldDark) },
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth(),
                        colors = accountFieldColors()
                    )
                    OutlinedTextField(
                        value = phone,
                        onValueChange = { phone = it },
                        label = { Text("Phone Number") },
                        leadingIcon = { Icon(Icons.Default.Phone, contentDescription = null, tint = LuxuryGoldDark) },
                        keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Phone),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth(),
                        colors = accountFieldColors()
                    )
                    LuxuryButton(
                        text = "Save Profile Changes",
                        isLoading = uiState.isSavingProfile,
                        enabled = fullName.isNotBlank() && !uiState.isLoadingProfile,
                        onClick = { viewModel.updateProfile(fullName.trim(), phone.trim().ifBlank { null }) }
                    )
                }
            }

            // Section II: Security & Password
            LuxuryCard {
                Column(
                    modifier = Modifier.padding(18.dp),
                    verticalArrangement = Arrangement.spacedBy(12.dp)
                ) {
                    Text(
                        text = "II · SECURITY & PASSWORD",
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            letterSpacing = 1.4.sp,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    OutlinedTextField(
                        value = currentPassword,
                        onValueChange = { currentPassword = it },
                        label = { Text("Current Password *") },
                        leadingIcon = { Icon(Icons.Default.Lock, contentDescription = null, tint = LuxuryGoldDark) },
                        trailingIcon = {
                            IconButton(onClick = { showCurrentPwd = !showCurrentPwd }) {
                                Icon(
                                    imageVector = if (showCurrentPwd) Icons.Default.VisibilityOff else Icons.Default.Visibility,
                                    contentDescription = "Toggle password"
                                )
                            }
                        },
                        visualTransformation = if (showCurrentPwd) VisualTransformation.None else PasswordVisualTransformation(),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth(),
                        colors = accountFieldColors()
                    )
                    OutlinedTextField(
                        value = newPassword,
                        onValueChange = { newPassword = it },
                        label = { Text("New Password (min 6 chars) *") },
                        leadingIcon = { Icon(Icons.Default.Key, contentDescription = null, tint = LuxuryGoldDark) },
                        trailingIcon = {
                            IconButton(onClick = { showNewPwd = !showNewPwd }) {
                                Icon(
                                    imageVector = if (showNewPwd) Icons.Default.VisibilityOff else Icons.Default.Visibility,
                                    contentDescription = "Toggle password"
                                )
                            }
                        },
                        visualTransformation = if (showNewPwd) VisualTransformation.None else PasswordVisualTransformation(),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth(),
                        colors = accountFieldColors()
                    )
                    OutlinedTextField(
                        value = confirmPassword,
                        onValueChange = { confirmPassword = it },
                        label = { Text("Confirm New Password *") },
                        leadingIcon = { Icon(Icons.Default.VerifiedUser, contentDescription = null, tint = LuxuryGoldDark) },
                        trailingIcon = {
                            IconButton(onClick = { showConfirmPwd = !showConfirmPwd }) {
                                Icon(
                                    imageVector = if (showConfirmPwd) Icons.Default.VisibilityOff else Icons.Default.Visibility,
                                    contentDescription = "Toggle password"
                                )
                            }
                        },
                        isError = !passwordsMatch,
                        supportingText = if (!passwordsMatch) {
                            { Text("Passwords do not match", color = LuxuryError) }
                        } else null,
                        visualTransformation = if (showConfirmPwd) VisualTransformation.None else PasswordVisualTransformation(),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth(),
                        colors = accountFieldColors()
                    )
                    LuxuryButton(
                        text = "Update Password",
                        isLoading = uiState.isChangingPassword,
                        enabled = canUpdatePassword,
                        containerColor = LuxuryGoldDark,
                        contentColor = LuxuryTextOnDark,
                        onClick = {
                            viewModel.changePassword(currentPassword, newPassword) {
                                currentPassword = ""
                                newPassword = ""
                                confirmPassword = ""
                            }
                        }
                    )
                }
            }
        }
    }
}

@Composable
private fun accountFieldColors() = OutlinedTextFieldDefaults.colors(
    focusedBorderColor = LuxuryGoldDark,
    unfocusedBorderColor = LuxuryBorderLight,
    focusedLabelColor = LuxuryGoldDark,
    cursorColor = LuxuryGoldDark,
    focusedTextColor = LuxuryInkPrimary,
    unfocusedTextColor = LuxuryInkPrimary
)
