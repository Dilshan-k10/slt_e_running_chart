// Rebuild the shareable Word document with Node.js; no external packages required.
// Run: node docs/api-proposal/export-document.cjs
// Or: node docs/api-proposal/export-document.cjs path/to/another-guide.md
const fs = require('node:fs');
const path = require('node:path');

const source = process.argv[2] ? path.resolve(process.argv[2]) : path.join(__dirname, 'e-running-chart-api-proposal.md');
const output = source.replace(/\.md$/i, '.docx');
if (source === output) throw new Error('Input must be a Markdown file');
const markdown = fs.readFileSync(source, 'utf8');
const versionMatch = markdown.match(/^Version: ([\d.]+) - (.+)$/m);
if (!versionMatch) throw new Error('Missing document version');
const proposalVersion = versionMatch[1];
const proposalStatus = versionMatch[2].trim();
const endpointCount = [...markdown.matchAll(/^\| [A-Z]\d{2} \| (?:GET|POST|PUT|PATCH|DELETE) \|/gm)].length;
const documentKind = endpointCount ? 'API proposal' : 'Local database setup';
const titleLines = [...markdown.matchAll(/^#{1,2} (.+)$/gm)].slice(0, 2).map(match => match[1]);
const documentTitle = titleLines.join(' - ');
const prepared = markdown.match(/^Prepared: (\d{1,2}) (\w+) (\d{4})/m);
const months = ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];
if (!prepared || !months.includes(prepared[2])) throw new Error('Missing or invalid prepared date');
const preparedYear = Number(prepared[3]), preparedMonth = months.indexOf(prepared[2]) + 1, preparedDay = Number(prepared[1]);
const preparedTimestamp = `${prepared[3]}-${String(preparedMonth).padStart(2, '0')}-${prepared[1].padStart(2, '0')}T00:00:00Z`;
const xml = value => String(value).replace(/[&<>"']/g, char => ({
  '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&apos;'
})[char]);
const hyperlinks = [];
const inline = text => text.split(/(`[^`]+`|\[[^\]]+\]\(https?:\/\/[^\s)]+\)|https?:\/\/[^\s<>]+)/).filter(Boolean).map(part => {
  const link = part.match(/^\[([^\]]+)\]\((https?:\/\/[^\s)]+)\)$/);
  if (link || /^https?:\/\//.test(part)) {
    const url = link ? link[2] : part;
    const label = link ? link[1] : part;
    const id = `rIdLink${hyperlinks.length + 1}`;
    hyperlinks.push({ id, url });
    return `<w:hyperlink r:id="${id}"><w:r><w:rPr><w:color w:val="176B92"/><w:u w:val="single"/></w:rPr><w:t xml:space="preserve">${xml(label)}</w:t></w:r></w:hyperlink>`;
  }
  const code = part.startsWith('`') && part.endsWith('`');
  return '<w:r>' + (code ? '<w:rPr><w:rFonts w:ascii="Consolas" w:hAnsi="Consolas"/><w:sz w:val="18"/></w:rPr>' : '') +
    '<w:t xml:space="preserve">' + xml(code ? part.slice(1, -1) : part) + '</w:t></w:r>';
}).join('');
const paragraph = (text, style = 'Normal') => '<w:p><w:pPr><w:pStyle w:val="' + style + '"/></w:pPr>' + inline(text) + '</w:p>';

function table(rows) {
  const count = rows[0].length;
  const widths = count === 3 ? (rows[0][0] === 'ID' ? [650, 850, 8406] : [1800, 3800, 4306]) :
    count === 2 ? [1900, 8006] : Array(count).fill(Math.floor(9906 / count));
  if (rows.some(row => row.length !== count)) throw new Error('Inconsistent Markdown table');
  const borders = ['top', 'left', 'bottom', 'right', 'insideH', 'insideV'].map(side =>
    `<w:${side} w:val="single" w:sz="4" w:color="D3DDE7"/>`).join('');
  const margins = ['top', 'left', 'bottom', 'right'].map(side =>
    `<w:${side} w:w="85" w:type="dxa"/>`).join('');
  return '<w:tbl><w:tblPr><w:tblW w:w="9906" w:type="dxa"/><w:tblLayout w:type="fixed"/><w:tblBorders>' +
    borders + '</w:tblBorders><w:tblCellMar>' + margins + '</w:tblCellMar></w:tblPr><w:tblGrid>' +
    widths.map(width => `<w:gridCol w:w="${width}"/>`).join('') + '</w:tblGrid>' +
    rows.map((row, index) => '<w:tr><w:trPr><w:cantSplit/>' + (index === 0 ? '<w:tblHeader/>' : '') + '</w:trPr>' +
      row.map((cell, column) => '<w:tc><w:tcPr>' + `<w:tcW w:w="${widths[column]}" w:type="dxa"/>` +
        (index === 0 ? '<w:shd w:fill="E7EEF5"/>' : index % 2 === 0 ? '<w:shd w:fill="F6F8FA"/>' : '') +
        '<w:vAlign w:val="top"/></w:tcPr>' + paragraph(cell, index === 0 ? 'TableHeader' : 'TableText') +
        '</w:tc>').join('') + '</w:tr>').join('') + '</w:tbl><w:p/>';
}

const lines = markdown.split(/\r?\n/);
const body = [];
let inCode = false;
for (let index = 0; index < lines.length; index++) {
  const line = lines[index].trimEnd();
  if (line.startsWith('```')) {
    inCode = !inCode;
    if (!inCode) body.push('<w:p/>');
  } else if (inCode) {
    body.push('<w:p><w:pPr><w:pStyle w:val="Code"/></w:pPr><w:r><w:t xml:space="preserve">' + xml(line) + '</w:t></w:r></w:p>');
  } else if (line.startsWith('|')) {
    const rows = [];
    while (index < lines.length && lines[index].trim().startsWith('|')) {
      const row = lines[index].trim();
      if (!/^\|[\s:|\-]+\|$/.test(row)) rows.push(row.slice(1, -1).split('|').map(cell => cell.trim()));
      index++;
    }
    index--;
    body.push(table(rows));
  } else if (/^#{1,3} /.test(line)) {
    const [, marks, text] = line.match(/^(#{1,3})\s+(.+)$/);
    body.push(paragraph(text, ['Title', 'Heading1', 'Heading2'][marks.length - 1]));
  } else if (line.startsWith('- ')) {
    body.push(paragraph('\u2022 ' + line.slice(2), 'ListText'));
  } else if (line) {
    body.push(paragraph(line));
  }
}
if (inCode) throw new Error('Unclosed Markdown code block');

const declaration = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>';
const document = declaration + '<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><w:body>' +
  body.join('') + '<w:sectPr><w:footerReference w:type="default" r:id="rId2"/><w:pgSz w:w="11906" w:h="16838"/><w:pgMar w:top="1000" w:right="1000" w:bottom="1000" w:left="1000" w:header="400" w:footer="500"/></w:sectPr></w:body></w:document>';
const style = (id, name, properties, runProperties = '', base = 'Normal') =>
  `<w:style w:type="paragraph" w:styleId="${id}"><w:name w:val="${name}"/><w:basedOn w:val="${base}"/><w:pPr>${properties}</w:pPr><w:rPr>${runProperties}</w:rPr></w:style>`;
const styles = declaration + '<w:styles xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">' +
  '<w:docDefaults><w:rPrDefault><w:rPr><w:rFonts w:ascii="Calibri" w:hAnsi="Calibri"/><w:sz w:val="21"/><w:color w:val="243447"/><w:lang w:val="en-GB"/></w:rPr></w:rPrDefault><w:pPrDefault><w:pPr><w:spacing w:after="110" w:line="260" w:lineRule="auto"/></w:pPr></w:pPrDefault></w:docDefaults>' +
  '<w:style w:type="paragraph" w:default="1" w:styleId="Normal"><w:name w:val="Normal"/><w:pPr><w:widowControl/></w:pPr></w:style>' +
  style('Title', 'Title', '<w:keepNext/><w:spacing w:before="180" w:after="180"/>', '<w:b/><w:color w:val="14395B"/><w:sz w:val="44"/>') +
  style('Heading1', 'heading 1', '<w:keepNext/><w:keepLines/><w:spacing w:before="280" w:after="140"/><w:outlineLvl w:val="0"/>', '<w:b/><w:color w:val="14395B"/><w:sz w:val="29"/>') +
  style('Heading2', 'heading 2', '<w:keepNext/><w:keepLines/><w:spacing w:before="220" w:after="95"/><w:outlineLvl w:val="1"/>', '<w:b/><w:color w:val="19617B"/><w:sz w:val="24"/>') +
  style('ListText', 'List Text', '<w:ind w:left="240" w:hanging="180"/><w:spacing w:after="75"/>') +
  style('Code', 'Code', '<w:spacing w:before="0" w:after="0" w:line="220" w:lineRule="auto"/><w:ind w:left="100"/><w:shd w:fill="F1F4F7"/>', '<w:rFonts w:ascii="Consolas" w:hAnsi="Consolas"/><w:sz w:val="18"/>') +
  style('TableText', 'Table Text', '<w:spacing w:after="30" w:line="230" w:lineRule="auto"/>', '<w:sz w:val="18"/>') +
  style('TableHeader', 'Table Header', '', '<w:b/><w:color w:val="14395B"/><w:sz w:val="18"/>', 'TableText') + '</w:styles>';
const footer = declaration + '<w:ftr xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:p><w:pPr><w:jc w:val="center"/></w:pPr><w:r><w:rPr><w:sz w:val="16"/><w:color w:val="64748B"/></w:rPr><w:t xml:space="preserve">' + xml(`SLT e-Running Chart | ${documentKind} v${proposalVersion} | Page `) + '</w:t></w:r><w:fldSimple w:instr="PAGE"><w:r><w:t>1</w:t></w:r></w:fldSimple></w:p></w:ftr>';
const types = declaration + '<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/>' +
  [['/word/document.xml', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml'], ['/word/styles.xml', 'application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml'], ['/word/footer1.xml', 'application/vnd.openxmlformats-officedocument.wordprocessingml.footer+xml'], ['/docProps/core.xml', 'application/vnd.openxmlformats-package.core-properties+xml']].map(([part, type]) => `<Override PartName="${part}" ContentType="${type}"/>`).join('') + '</Types>';
const relation = (id, type, target) => `<Relationship Id="${id}" Type="${type}" Target="${target}"/>`;
const relStart = declaration + '<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">';
const office = 'http://schemas.openxmlformats.org/officeDocument/2006/relationships/';
const rootRels = relStart + relation('rId1', office + 'officeDocument', 'word/document.xml') + relation('rId2', 'http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties', 'docProps/core.xml') + '</Relationships>';
const docRels = relStart + relation('rId1', office + 'styles', 'styles.xml') + relation('rId2', office + 'footer', 'footer1.xml') +
  hyperlinks.map(link => `<Relationship Id="${link.id}" Type="${office}hyperlink" Target="${xml(link.url)}" TargetMode="External"/>`).join('') + '</Relationships>';
const documentSubject = endpointCount ? `${endpointCount} proposed API operations; ${proposalStatus}` : `Step 0 onward; ${proposalStatus}`;
const core = declaration + '<cp:coreProperties xmlns:cp="http://schemas.openxmlformats.org/package/2006/metadata/core-properties" xmlns:dc="http://purl.org/dc/elements/1.1/" xmlns:dcterms="http://purl.org/dc/terms/" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"><dc:title>' + xml(documentTitle) + '</dc:title><dc:subject>' + xml(documentSubject) + '</dc:subject><dc:creator>SLT e-Running Chart project team</dc:creator><cp:version>' + xml(proposalVersion) + '</cp:version><dcterms:created xsi:type="dcterms:W3CDTF">' + preparedTimestamp + '</dcterms:created><dcterms:modified xsi:type="dcterms:W3CDTF">' + preparedTimestamp + '</dcterms:modified></cp:coreProperties>';

// A small ZIP writer using stored entries. DOCX is an Office Open XML ZIP package.
const crcTable = Array.from({ length: 256 }, (_, index) => {
  let value = index;
  for (let bit = 0; bit < 8; bit++) value = (value >>> 1) ^ ((value & 1) ? 0xedb88320 : 0);
  return value >>> 0;
});
function crc32(buffer) {
  let crc = 0xffffffff;
  for (const byte of buffer) crc = (crc >>> 8) ^ crcTable[(crc ^ byte) & 255];
  return (crc ^ 0xffffffff) >>> 0;
}
function zip(parts) {
  const locals = [], central = [];
  let offset = 0;
  const date = ((preparedYear - 1980) << 9) | (preparedMonth << 5) | preparedDay;
  for (const [name, text] of Object.entries(parts)) {
    const fileName = Buffer.from(name, 'utf8'), data = Buffer.from(text, 'utf8');
    const checksum = crc32(data);
    const header = Buffer.alloc(30);
    header.writeUInt32LE(0x04034b50, 0); header.writeUInt16LE(20, 4);
    header.writeUInt16LE(0x800, 6); header.writeUInt16LE(date, 12);
    header.writeUInt32LE(checksum, 14); header.writeUInt32LE(data.length, 18);
    header.writeUInt32LE(data.length, 22); header.writeUInt16LE(fileName.length, 26);
    locals.push(header, fileName, data);
    const directory = Buffer.alloc(46);
    directory.writeUInt32LE(0x02014b50, 0); directory.writeUInt16LE(20, 4);
    directory.writeUInt16LE(20, 6); directory.writeUInt16LE(0x800, 8);
    directory.writeUInt16LE(date, 14); directory.writeUInt32LE(checksum, 16);
    directory.writeUInt32LE(data.length, 20); directory.writeUInt32LE(data.length, 24);
    directory.writeUInt16LE(fileName.length, 28); directory.writeUInt32LE(offset, 42);
    central.push(directory, fileName);
    offset += header.length + fileName.length + data.length;
  }
  const directory = Buffer.concat(central), end = Buffer.alloc(22);
  const count = Object.keys(parts).length;
  end.writeUInt32LE(0x06054b50, 0); end.writeUInt16LE(count, 8); end.writeUInt16LE(count, 10);
  end.writeUInt32LE(directory.length, 12); end.writeUInt32LE(offset, 16);
  return Buffer.concat([...locals, directory, end]);
}
fs.writeFileSync(output, zip({
  '[Content_Types].xml': types, '_rels/.rels': rootRels,
  'word/document.xml': document, 'word/styles.xml': styles,
  'word/footer1.xml': footer, 'word/_rels/document.xml.rels': docRels,
  'docProps/core.xml': core
}));
console.log(JSON.stringify({ output, bytes: fs.statSync(output).size }));
