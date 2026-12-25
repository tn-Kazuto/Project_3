import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const INFRA_LOAD_OR_CHAOS_RE =
  /\bk6\b|soak\s*test|4\s*giờ|\b\d{2,4}\s*vu\b|docker\s+stats|docker\s+(?:stop|kill|pause|restart)|container\s+(?:sqlserver|rabbitmq|redis)\s+bị\s+dừng|ngắt\s+kết\s+nối\s+tcp\s+tới\s+sql\s+server|tắt\s+container/i;

const CROSS_PLATFORM_DEVICE_RE =
  /\bsafari\b|\bios\b|\biphone\b|\bipad\b|\bmacos\b|\bvoiceover\b|\bnvda\b|\bfirefox\b|webkit/i;

function parseCsvRecords(content) {
  const records = [];
  let curRecord = [];
  let curField = '';
  let inQuotes = false;
  const start = content.charCodeAt(0) === 0xfeff ? 1 : 0;

  for (let i = start; i < content.length; i += 1) {
    const ch = content[i];
    if (inQuotes) {
      if (ch === '"') {
        if (i + 1 < content.length && content[i + 1] === '"') {
          curField += '"';
          i += 1;
        } else {
          inQuotes = false;
        }
      } else {
        curField += ch;
      }
    } else if (ch === '"') {
      inQuotes = true;
    } else if (ch === ',') {
      curRecord.push(curField);
      curField = '';
    } else if (ch === '\r' || ch === '\n') {
      if (ch === '\r' && i + 1 < content.length && content[i + 1] === '\n') {
        i += 1;
      }
      curRecord.push(curField);
      curField = '';
      if (curRecord.length > 1) {
        records.push(curRecord);
      }
      curRecord = [];
    } else {
      curField += ch;
    }
  }

  if (curField.length > 0 || curRecord.length > 0) {
    curRecord.push(curField);
    records.push(curRecord);
  }
  return records;
}

export function loadFrontendAndUiNfrCsvCases() {
  const csvPath = path.resolve(__dirname, '..', '..', '..', 'plans', 'test-cases', '00-JamesThew-test-cases-master.csv');
  const raw = fs.readFileSync(csvPath, 'utf8');
  const records = parseCsvRecords(raw);

  const casesMap = new Map();
  const tuples = [];

  for (let i = 1; i < records.length; i += 1) {
    const cols = records[i];
    if (cols.length < 8) continue;

    const caseId = cols[1].trim();
    const parts = caseId.split('-');
    if (parts.length < 3) continue;

    const prefix = parts[0];
    const featureGroup = `${parts[0]}-${parts[1]}`;
    const isTarget = prefix === 'UI' || featureGroup === 'NFR-A11Y' || featureGroup === 'NFR-COMPAT';
    if (!isTarget) continue;

    const testName = cols[2];
    const steps = cols[5];
    const testData = cols[6];
    const expected = cols[7];
    const combined = `${testName} ${testData} ${steps}`;

    if (INFRA_LOAD_OR_CHAOS_RE.test(combined)) continue;
    if ((featureGroup === 'NFR-A11Y' || featureGroup === 'NFR-COMPAT') && CROSS_PLATFORM_DEVICE_RE.test(combined)) {
      continue;
    }

    const seq = Number.parseInt(parts[parts.length - 1], 10) || i;
    const isErrorExpected =
      /\b40[01349]\b|\b422\b|\b50[0234]\b|bắt lỗi|từ chối|không hợp lệ|invalid|reject|blocked/i.test(expected);

    casesMap.set(caseId, {
      caseId,
      prefix,
      featureGroup,
      seq,
      testName,
      testData,
      expected,
      isErrorExpected,
    });
    tuples.push([caseId, featureGroup]);
  }

  return { casesMap, tuples };
}
