import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Rigester } from './rigester';

describe('Rigester', () => {
  let component: Rigester;
  let fixture: ComponentFixture<Rigester>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Rigester],
    }).compileComponents();

    fixture = TestBed.createComponent(Rigester);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
