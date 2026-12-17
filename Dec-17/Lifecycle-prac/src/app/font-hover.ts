
import { Directive, signal, input } from '@angular/core';

@Directive({
  selector: '[appFontHover]',
  host: {
    '(mouseenter)': 'isHovered.set(true)',
    '(mouseleave)': 'isHovered.set(false)',
    '[style.fontSize]': 'isHovered() ? appFontHover() : null'
  }
})
export class FontHover {
  appFontHover = input('24px');

  isHovered = signal(false);
}
