package com.jamesthew.culinary.presentation.auth

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.RegisterRequest
import com.jamesthew.culinary.presentation.common.LuxuryButton
import com.jamesthew.culinary.presentation.common.LuxuryTopBar

@Composable
fun RegisterScreen(
    viewModel: AuthViewModel,
    onRegisterSuccess: () -> Unit,
    onBackToLogin: () -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()

    var username by remember { mutableStateOf("") }
    var fullName by remember { mutableStateOf("") }
    var email by remember { mutableStateOf("") }
    var phone by remember { mutableStateOf("") }
    var password by remember { mutableStateOf("") }
    var confirmPassword by remember { mutableStateOf("") }
    var localError by remember { mutableStateOf<String?>(null) }
    var planType by remember { mutableStateOf("YEARLY") }
    var cardHolderName by remember { mutableStateOf("") }
    var cardNumber by remember { mutableStateOf("") }
    var expiryDate by remember { mutableStateOf("12/28") }
    var cvv by remember { mutableStateOf("") }

    LaunchedEffect(uiState.isSuccess) {
        if (uiState.isSuccess) {
            onRegisterSuccess()
        }
    }

    Scaffold(
        topBar = {
            LuxuryTopBar(
                title = "Join Culinary Circle",
                subtitle = "II · VIP MEMBERSHIP & CHECKOUT",
                navigationIcon = {
                    IconButton(onClick = onBackToLogin) {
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
            val displayError = localError ?: uiState.error
            if (!displayError.isNullOrBlank()) {
                Surface(
                    color = LuxuryErrorBg,
                    shape = RoundedCornerShape(6.dp),
                    border = BorderStroke(1.dp, LuxuryError.copy(alpha = 0.35f)),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Text(
                        text = displayError,
                        color = LuxuryError,
                        style = MaterialTheme.typography.bodyMedium,
                        modifier = Modifier.padding(12.dp)
                    )
                }
            }

            // Step 1: Member Profile
            Surface(
                color = LuxuryCardWhite,
                shape = RoundedCornerShape(8.dp),
                border = BorderStroke(1.dp, LuxuryBorderLight),
                modifier = Modifier.fillMaxWidth()
            ) {
                Column(
                    modifier = Modifier.padding(16.dp),
                    verticalArrangement = Arrangement.spacedBy(10.dp)
                ) {
                    Text(
                        text = "I · MEMBER PROFILE",
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            letterSpacing = 1.4.sp,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    RegisterField(value = username, onValueChange = { username = it }, label = "Username *")
                    RegisterField(value = fullName, onValueChange = { fullName = it }, label = "Full Name *")
                    RegisterField(
                        value = email,
                        onValueChange = { email = it },
                        label = "Email Address *",
                        keyboardType = KeyboardType.Email
                    )
                    RegisterField(
                        value = phone,
                        onValueChange = { phone = it },
                        label = "Phone (Optional)",
                        keyboardType = KeyboardType.Phone
                    )
                    OutlinedTextField(
                        value = password,
                        onValueChange = { password = it; localError = null },
                        label = { Text("Password (min 6 chars) *") },
                        visualTransformation = PasswordVisualTransformation(),
                        keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Password),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth(),
                        colors = registerFieldColors()
                    )
                    OutlinedTextField(
                        value = confirmPassword,
                        onValueChange = { confirmPassword = it; localError = null },
                        label = { Text("Confirm Password *") },
                        visualTransformation = PasswordVisualTransformation(),
                        keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Password),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth(),
                        colors = registerFieldColors()
                    )
                }
            }

            // Step 2: VIP Subscription Tier
            Surface(
                color = LuxuryCardWhite,
                shape = RoundedCornerShape(8.dp),
                border = BorderStroke(1.dp, LuxuryBorderLight),
                modifier = Modifier.fillMaxWidth()
            ) {
                Column(
                    modifier = Modifier.padding(16.dp),
                    verticalArrangement = Arrangement.spacedBy(10.dp)
                ) {
                    Text(
                        text = "II · SELECT VIP SUBSCRIPTION",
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
                        PlanOptionCard(
                            title = "Monthly",
                            price = "$10 / mo",
                            subtitle = "Flexible access",
                            selected = planType == "MONTHLY",
                            onClick = { planType = "MONTHLY" },
                            modifier = Modifier.weight(1f)
                        )
                        PlanOptionCard(
                            title = "Annual VIP",
                            price = "$100 / yr",
                            subtitle = "Save 17% · Best",
                            selected = planType == "YEARLY",
                            onClick = { planType = "YEARLY" },
                            modifier = Modifier.weight(1f)
                        )
                    }
                }
            }

            // Step 3: Payment Details
            Surface(
                color = LuxuryCardWhite,
                shape = RoundedCornerShape(8.dp),
                border = BorderStroke(1.dp, LuxuryBorderLight),
                modifier = Modifier.fillMaxWidth()
            ) {
                Column(
                    modifier = Modifier.padding(16.dp),
                    verticalArrangement = Arrangement.spacedBy(10.dp)
                ) {
                    Text(
                        text = "III · PAYMENT DETAILS",
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            letterSpacing = 1.4.sp,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    RegisterField(value = cardHolderName, onValueChange = { cardHolderName = it }, label = "Cardholder Name *")
                    RegisterField(
                        value = cardNumber,
                        onValueChange = { cardNumber = it },
                        label = "Card Number (16 digits) *",
                        keyboardType = KeyboardType.Number
                    )
                    Row(
                        modifier = Modifier.fillMaxWidth(),
                        horizontalArrangement = Arrangement.spacedBy(10.dp)
                    ) {
                        RegisterField(
                            value = expiryDate,
                            onValueChange = { expiryDate = it },
                            label = "MM/YY *",
                            modifier = Modifier.weight(1f)
                        )
                        RegisterField(
                            value = cvv,
                            onValueChange = { cvv = it },
                            label = "CVV *",
                            keyboardType = KeyboardType.NumberPassword,
                            modifier = Modifier.weight(1f)
                        )
                    }
                }
            }

            LuxuryButton(
                text = if (planType == "YEARLY") "Complete Registration ($100)" else "Complete Registration ($10)",
                isLoading = uiState.isLoading,
                containerColor = LuxuryCharcoal,
                contentColor = LuxuryTextOnDark,
                onClick = {
                    when {
                        username.isBlank() || fullName.isBlank() || email.isBlank() -> {
                            localError = "Please fill in username, full name, and email."
                            return@LuxuryButton
                        }
                        password.length < 6 -> {
                            localError = "Password must be at least 6 characters."
                            return@LuxuryButton
                        }
                        password != confirmPassword -> {
                            localError = "Password and confirmation password do not match."
                            return@LuxuryButton
                        }
                        cardHolderName.isBlank() || cardNumber.isBlank() || expiryDate.isBlank() || cvv.isBlank() -> {
                            localError = "Please fill in all payment details."
                            return@LuxuryButton
                        }
                    }
                    localError = null
                    viewModel.register(
                        RegisterRequest(
                            username = username.trim(),
                            fullName = fullName.trim(),
                            email = email.trim(),
                            phone = phone.trim().ifBlank { null },
                            password = password,
                            confirmPassword = confirmPassword,
                            planType = planType,
                            cardHolderName = cardHolderName.trim(),
                            cardNumber = cardNumber.trim(),
                            expiryDate = expiryDate.trim(),
                            cvv = cvv.trim()
                        )
                    )
                }
            )

            TextButton(
                onClick = onBackToLogin,
                modifier = Modifier.align(Alignment.CenterHorizontally)
            ) {
                Text("Already a member? Sign In", color = LuxuryGoldDark, fontWeight = FontWeight.Bold)
            }
        }
    }
}

@Composable
private fun PlanOptionCard(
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
        color = if (selected) LuxuryCharcoal else LuxuryAlabaster,
        border = BorderStroke(if (selected) 2.dp else 1.dp, if (selected) LuxuryGold else LuxuryBorderLight)
    ) {
        Column(modifier = Modifier.padding(14.dp)) {
            Text(
                text = title.uppercase(),
                style = MaterialTheme.typography.labelSmall.copy(
                    color = if (selected) LuxuryGoldLight else LuxuryGoldDark,
                    fontWeight = FontWeight.Bold
                )
            )
            Spacer(modifier = Modifier.height(4.dp))
            Text(
                text = price,
                style = MaterialTheme.typography.titleLarge.copy(
                    fontFamily = FontFamily.Serif,
                    color = if (selected) LuxuryTextOnDark else LuxuryInkPrimary,
                    fontWeight = FontWeight.Bold
                )
            )
            Spacer(modifier = Modifier.height(2.dp))
            Text(
                text = subtitle,
                style = MaterialTheme.typography.bodySmall.copy(
                    color = if (selected) LuxuryTextMutedOnDark else LuxuryInkSecondary
                )
            )
        }
    }
}

@Composable
private fun RegisterField(
    value: String,
    onValueChange: (String) -> Unit,
    label: String,
    keyboardType: KeyboardType = KeyboardType.Text,
    modifier: Modifier = Modifier
) {
    OutlinedTextField(
        value = value,
        onValueChange = onValueChange,
        label = { Text(label) },
        keyboardOptions = KeyboardOptions(keyboardType = keyboardType),
        singleLine = true,
        modifier = modifier.fillMaxWidth(),
        colors = registerFieldColors()
    )
}

@Composable
private fun registerFieldColors() = OutlinedTextFieldDefaults.colors(
    focusedBorderColor = LuxuryGoldDark,
    unfocusedBorderColor = LuxuryBorderLight,
    focusedLabelColor = LuxuryGoldDark,
    unfocusedLabelColor = LuxuryInkSecondary,
    focusedTextColor = LuxuryInkPrimary,
    unfocusedTextColor = LuxuryInkPrimary,
    focusedContainerColor = LuxuryAlabaster,
    unfocusedContainerColor = LuxuryAlabaster
)
