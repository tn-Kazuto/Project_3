/**
 * Bilingual (Vietnamese & English) profanity filter with culinary false-positive protection.
 * Avoids flagging legitimate Vietnamese cooking words ("1 lon sữa", "bưởi", "đu đủ", "các gia vị")
 * and English culinary terms ("shiitake", "cocktail", "sea bass", "classic").
 */

export const PROFANITY_ERROR_MESSAGE =
  'Your submission contains inappropriate or offensive language. Please use respectful wording.';

const ACCENTED_BANNED_TOKENS = new Set([
  'địt', 'lồn', 'buồi', 'cặc', 'đéo', 'đĩ', 'đụ',
  'đm', 'đkm', 'đcm', 'đmm', 'dm', 'dkm', 'dcm', 'dmm',
  'vcl', 'vl', 'vkl', 'clgt',
  'fuck', 'fucking', 'fucker', 'motherfucker', 'fck', 'fuk',
  'shit', 'bullshit', 'bitch', 'bitches', 'asshole', 'bastard',
  'dickhead', 'cunt', 'whore', 'slut', 'stfu', 'wtf',
]);

const ACCENTED_BANNED_PHRASES = [
  'địt mẹ', 'địt con mẹ', 'đụ má', 'đụ mẹ', 'cái lồn', 'con lồn',
  'vãi lồn', 'mặt lồn', 'hãm lồn', 'xạo lồn', 'web lồn',
  'con cặc', 'cái cặc', 'đầu buồi', 'đéo mẹ', 'chó đẻ', 'óc chó', 'khốn nạn',
];

const UNACCENTED_BANNED_PHRASES = [
  'dit me', 'dit con me', 'dit ma', 'dit cu', 'dit cha',
  'du ma', 'du me', 'du con me',
  'con cac', 'cai cac', 'dau buoi', 'con buoi', 'cai buoi',
  'cai lon', 'vai lon', 'mat lon', 'ham lon', 'xao lon', 'nung lon', 'web lon', 'do lon', 'nhu lon',
  'deo me', 'oc cho', 'cho de', 'khon nan',
  'f u c k', 's h i t', 'b i t c h', 'd i t', 'l o n',
];

// Single letters chained by separators, e.g. "đ.ị.t", "l_ồ_n", "f-u-c-k".
const OBFUSCATED_CHAIN_RE = /(?<![\p{L}\p{N}])\p{L}(?:[._\-*]+\p{L})+(?![\p{L}\p{N}])/gu;
const WORD_TOKEN_RE = /[\p{L}\p{N}]+/gu;

const stripVietnameseDiacritics = (value) =>
  value
    .replace(/đ/g, 'd')
    .replace(/Đ/g, 'd')
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .normalize('NFC');

const collapseObfuscation = (raw) => {
  const current = raw
    .normalize('NFC')
    .toLowerCase()
    .replace(OBFUSCATED_CHAIN_RE, (chain) => chain.replace(/[._\-*]+/g, ''));

  return current
    .replace(/f\*+ck/g, 'fuck')
    .replace(/sh\*+t/g, 'shit')
    .replace(/b\*+tch/g, 'bitch')
    .replace(/đ\*+t/g, 'địt')
    .replace(/l\*+n/g, 'lồn');
};

const isSingleValueProfane = (raw) => {
  if (typeof raw !== 'string' || !raw.trim()) return false;

  const cleaned = collapseObfuscation(raw);
  const tokens = cleaned.match(WORD_TOKEN_RE) || [];
  if (tokens.length === 0) return false;

  for (const token of tokens) {
    if (ACCENTED_BANNED_TOKENS.has(token)) {
      return true;
    }
  }

  const joinedAccented = ` ${tokens.join(' ')} `;
  for (const phrase of ACCENTED_BANNED_PHRASES) {
    if (joinedAccented.includes(` ${phrase} `)) {
      return true;
    }
  }

  const strippedJoined = ` ${stripVietnameseDiacritics(tokens.join(' '))} `;
  for (const phrase of UNACCENTED_BANNED_PHRASES) {
    if (strippedJoined.includes(` ${phrase} `)) {
      return true;
    }
  }

  return false;
};

export const containsProfanity = (...values) => values.some((item) => isSingleValueProfane(item));
