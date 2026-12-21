import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Compaigns } from './compaigns';

describe('Compaigns', () => {
  let component: Compaigns;
  let fixture: ComponentFixture<Compaigns>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Compaigns],
    }).compileComponents();

    fixture = TestBed.createComponent(Compaigns);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
