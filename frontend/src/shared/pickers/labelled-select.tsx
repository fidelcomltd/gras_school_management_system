import { Select, SelectContent, SelectItem, SelectTrigger } from '@/components/ui/select';

const CLEAR = '__clear__';

/** A small labelled select for the results screens' class and subject choosers. */
export function LabelledSelect({
  label,
  value,
  options,
  onChange,
  placeholder,
  className = 'w-52',
  clearLabel,
}: {
  label: string;
  value: string;
  options: { value: string; label: string }[];
  onChange: (value: string) => void;
  placeholder: string;
  className?: string | undefined;
  /** For an optional field: a first option, such as "Not known", that sets the value back to blank. */
  clearLabel?: string | undefined;
}) {
  const items = clearLabel ? [{ value: CLEAR, label: clearLabel }, ...options] : options;
  return (
    <div className={className}>
      <Select items={items} value={value || null} onValueChange={(next) => next && onChange(next === CLEAR ? '' : next)}>
        <SelectTrigger aria-label={label} placeholder={placeholder} />
        <SelectContent>
          {items.map((option) => (
            <SelectItem key={option.value} value={option.value}>
              {option.label}
            </SelectItem>
          ))}
        </SelectContent>
      </Select>
    </div>
  );
}
