package com.jamesthew.culinary.presentation.auth

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Lock
import androidx.compose.material.icons.filled.Person
import androidx.compose.material.icons.filled.Visibility
import androidx.compose.material.icons.filled.VisibilityOff
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.text.input.VisualTransformation
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.presentation.common.LuxuryButton

@Composable
fun LoginScreen(
    viewModel: AuthViewModel,
    onLoginSuccess: () -> Unit,
    onNavigateToRegister: () -> Unit,
    onContinueAsGuest: () -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()
    var username by remember { mutableStateOf("") }
    var password by remember { mutableStateOf("") }
    var showPassword by remember { mutableStateOf(false) }

    LaunchedEffect(uiState.isSuccess) {
        if (uiState.isSuccess) {
            onLoginSuccess()
        }
    }

    Column(
        modifier = Modifier
            .fillMaxSize()
            .background(LuxuryAlabaster)
            .verticalScroll(rememberScrollState()),
        horizontalAlignment = Alignment.CenterHorizontally
    ) {
        // Luxury Charcoal Header Banner
        Box(
            modifier = Modifier
                .fillMaxWidth()
                .background(LuxuryCharcoal)
                .padding(horizontal = 24.dp, vertical = 40.dp),
            contentAlignment = Alignment.Center
        ) {
            Column(horizontalAlignment = Alignment.CenterHorizontally) {
                Text(
                    text = "I · CREDENTIALS & ACCESS",
                    style = MaterialTheme.typography.labelSmall.copy(
                        letterSpacing = 2.sp,
                        color = LuxuryGoldLight
                    )
                )
                Spacer(modifier = Modifier.height(8.dp))
                Text(
                    text = "JAMES THEW",
                    style = MaterialTheme.typography.displayLarge.copy(
                        fontFamily = FontFamily.Serif,
                        fontWeight = FontWeight.Bold,
                        letterSpacing = 3.sp,
                        color = LuxuryTextOnDark
                    )
                )
                Text(
                    text = "5-STAR CULINARY ATELIER",
                    style = MaterialTheme.typography.labelSmall.copy(
                        letterSpacing = 2.sp,
                        color = LuxuryTextMutedOnDark
                    ),
                    modifier = Modifier.padding(top = 4.dp)
                )
            }
        }

        // Crisp White Form Card
        Surface(
            color = LuxuryCardWhite,
            shape = RoundedCornerShape(8.dp),
            border = BorderStroke(1.dp, LuxuryBorderLight),
            shadowElevation = 2.dp,
            modifier = Modifier
                .fillMaxWidth()
                .padding(20.dp)
        ) {
            Column(modifier = Modifier.padding(20.dp)) {
                Text(
                    text = "Member Sign In",
                    style = MaterialTheme.typography.titleLarge,
                    color = LuxuryInkPrimary
                )
                Text(
                    text = "Unlock exclusive VIP recipes, culinary tips, and instant Chef alerts",
                    style = MaterialTheme.typography.bodyMedium,
                    color = LuxuryInkSecondary,
                    modifier = Modifier.padding(top = 4.dp, bottom = 20.dp)
                )

                if (uiState.error != null) {
                    Surface(
                        color = LuxuryErrorBg,
                        shape = RoundedCornerShape(6.dp),
                        border = BorderStroke(1.dp, LuxuryError.copy(alpha = 0.3f)),
                        modifier = Modifier
                            .fillMaxWidth()
                            .padding(bottom = 16.dp)
                    ) {
                        Text(
                            text = uiState.error ?: "",
                            color = LuxuryError,
                            style = MaterialTheme.typography.bodyMedium,
                            modifier = Modifier.padding(12.dp)
                        )
                    }
                }

                OutlinedTextField(
                    value = username,
                    onValueChange = { username = it },
                    label = { Text("Email or Username") },
                    leadingIcon = { Icon(Icons.Default.Person, contentDescription = null, tint = LuxuryGoldDark) },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth(),
                    colors = OutlinedTextFieldDefaults.colors(
                        focusedBorderColor = LuxuryGoldDark,
                        unfocusedBorderColor = LuxuryBorderLight,
                        focusedLabelColor = LuxuryGoldDark,
                        unfocusedLabelColor = LuxuryInkSecondary,
                        focusedTextColor = LuxuryInkPrimary,
                        unfocusedTextColor = LuxuryInkPrimary,
                        focusedContainerColor = LuxuryAlabaster,
                        unfocusedContainerColor = LuxuryAlabaster
                    )
                )

                Spacer(modifier = Modifier.height(14.dp))

                OutlinedTextField(
                    value = password,
                    onValueChange = { password = it },
                    label = { Text("Password") },
                    leadingIcon = { Icon(Icons.Default.Lock, contentDescription = null, tint = LuxuryGoldDark) },
                    trailingIcon = {
                        IconButton(onClick = { showPassword = !showPassword }) {
                            Icon(
                                imageVector = if (showPassword) Icons.Default.VisibilityOff else Icons.Default.Visibility,
                                contentDescription = if (showPassword) "Hide password" else "Show password",
                                tint = LuxuryInkSecondary
                            )
                        }
                    },
                    visualTransformation = if (showPassword) VisualTransformation.None else PasswordVisualTransformation(),
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Password),
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth(),
                    colors = OutlinedTextFieldDefaults.colors(
                        focusedBorderColor = LuxuryGoldDark,
                        unfocusedBorderColor = LuxuryBorderLight,
                        focusedLabelColor = LuxuryGoldDark,
                        unfocusedLabelColor = LuxuryInkSecondary,
                        focusedTextColor = LuxuryInkPrimary,
                        unfocusedTextColor = LuxuryInkPrimary,
                        focusedContainerColor = LuxuryAlabaster,
                        unfocusedContainerColor = LuxuryAlabaster
                    )
                )

                Spacer(modifier = Modifier.height(22.dp))

                LuxuryButton(
                    text = "Sign In",
                    isLoading = uiState.isLoading,
                    containerColor = LuxuryGold,
                    contentColor = LuxuryCharcoal,
                    onClick = { viewModel.login(username.trim(), password) }
                )

                Spacer(modifier = Modifier.height(10.dp))

                LuxuryButton(
                    text = "Join VIP Membership (Register)",
                    containerColor = LuxuryCharcoal,
                    contentColor = LuxuryTextOnDark,
                    onClick = onNavigateToRegister
                )

                Spacer(modifier = Modifier.height(10.dp))

                OutlinedButton(
                    onClick = onContinueAsGuest,
                    modifier = Modifier
                        .fillMaxWidth()
                        .height(46.dp),
                    shape = RoundedCornerShape(6.dp),
                    border = BorderStroke(1.dp, LuxuryBorderLight),
                    colors = ButtonDefaults.outlinedButtonColors(contentColor = LuxuryInkPrimary)
                ) {
                    Text(
                        text = "Continue as Guest (Free Recipes)",
                        style = MaterialTheme.typography.bodyMedium.copy(fontWeight = FontWeight.Medium)
                    )
                }
            }
        }
    }
}
