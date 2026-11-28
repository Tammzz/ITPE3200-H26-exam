import Icon from './Icon'

export interface InfoRow {
  icon: string // A sprite icon, or '' for a row that keeps an empty icon space so its text lines up
  text: string
}

/* One icon + text row (Figma Information / Icon + text row), as Subapp 1's _InfoRow. The icon is decorative. */
export function InfoRowItem({ icon, text }: InfoRow) {
  return (
    <div className="info-row">
      {icon ? <Icon name={icon} /> : <span className="info-row-no-icon" aria-hidden="true"></span>}
      <span className="info-row-text">{text}</span>
    </div>
  )
}

/* Icon + text list (Figma Information / Icon + text list), as Subapp 1's _InfoList: an optional title, then the rows.
   compact and plain are the two Figma modes: compact rows, and no dividers.
   role="list" keeps the list semantics in Safari with VoiceOver, which drops them once the list style is reset. */
export default function InfoList({ rows, title, compact = false, plain = false }:
  { rows: InfoRow[]; title?: string; compact?: boolean; plain?: boolean }) {
  return (
    <div className={`info-list${compact ? ' info-list-compact' : ''}${plain ? ' info-list-plain' : ''}`}>
      {title && <h2 className="info-list-title">{title}</h2>}
      <ul className="info-list-rows" role="list">
        {rows.map(row => (
          <li key={row.text}><InfoRowItem {...row} /></li>
        ))}
      </ul>
    </div>
  )
}
