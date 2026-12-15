import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DayWeek } from './day-week';

describe('DayWeek', () => {
  let component: DayWeek;
  let fixture: ComponentFixture<DayWeek>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DayWeek],
    }).compileComponents();

    fixture = TestBed.createComponent(DayWeek);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
