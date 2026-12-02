const ROMAN_NUMERALS = [
  'I', 'II', 'III', 'IV', 'V', 'VI', 'VII', 'VIII', 'IX', 'X',
  'XI', 'XII', 'XIII', 'XIV', 'XV', 'XVI', 'XVII', 'XVIII', 'XIX', 'XX',
];

export const toRoman = (num) => ROMAN_NUMERALS[num - 1] || num.toString();

const PAIRING_NOTES = {
  Italian: 'Pairs sublimely with an aged Barolo or crisp Pinot Grigio from Friuli. Serve at 16°C.',
  Vegetarian: 'Best accompanied by an aromatic Sauvignon Blanc or chilled restorative herbal infusion.',
  Juices: 'Enjoy fresh within 20 minutes of cold-press extraction to preserve active botanical enzymes.',
};

export const getPairingNote = (categoryName) =>
  PAIRING_NOTES[categoryName] || 'Pairs exceptionally with a full-bodied Cabernet Sauvignon or Tuscan Chianti Classico.';
