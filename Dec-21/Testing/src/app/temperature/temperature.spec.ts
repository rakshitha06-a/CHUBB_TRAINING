import { TestBed, ComponentFixture } from '@angular/core/testing';
import { Temperature } from './temperature';
import { describe, it, expect, beforeEach } from 'vitest';

describe('Temperature Component', () => {

  let component: Temperature;
  let fixture: ComponentFixture<Temperature>;

  beforeEach(() => {

    TestBed.configureTestingModule({
      imports: [Temperature]
    });

    fixture = TestBed.createComponent(Temperature);

    component = fixture.componentInstance;

    fixture.detectChanges();

  });

  it('should create the component', () => {

    expect(component).toBeTruthy();

  });

  it('should check initial temperature', () => {

    expect(component.temperature()).toBe(24);

  });


  it('should increase temperature', () => {

    component.increase();

    expect(component.temperature()).toBe(25);

  });


  it('should decrease temperature', () => {

    component.decrease();

    expect(component.temperature()).toBe(23);

  });

 
  it('should reset temperature to 24', () => {

    component.increase();
    component.increase();

    component.reset();

    expect(component.temperature()).toBe(24);

  });

 
  it('should not increase temperature above 30', () => {

    component.temperature.set(30);

    component.increase();

    expect(component.temperature()).toBe(30);

  });


  it('should not decrease temperature below 16', () => {

    component.temperature.set(16);

    component.decrease();

    expect(component.temperature()).toBe(16);

  });

  it('should increase when the button is clicked', () => {

    let button = fixture.nativeElement.querySelector('#increase');

    button.click();

    fixture.detectChanges();

    let heading = fixture.nativeElement.querySelector('#temperature');

    expect(heading.textContent.trim()).toBe('25°C');

  });

  it('should decrease when the button is clicked', () => {

    let button = fixture.nativeElement.querySelector('#decrease');

    button.click();

    fixture.detectChanges();

    let heading = fixture.nativeElement.querySelector('#temperature');

    expect(heading.textContent.trim()).toBe('23°C');

  });

  it('should reset when the button is clicked', () => {

    component.increase();

    fixture.detectChanges();

    let button = fixture.nativeElement.querySelector('#reset');

    button.click();

    fixture.detectChanges();

    let heading = fixture.nativeElement.querySelector('#temperature');

    expect(heading.textContent.trim()).toBe('24°C');

  });

});
