import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Updatemarks } from './updatemarks';

describe('Updatemarks', () => {
  let component: Updatemarks;
  let fixture: ComponentFixture<Updatemarks>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Updatemarks],
    }).compileComponents();

    fixture = TestBed.createComponent(Updatemarks);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
