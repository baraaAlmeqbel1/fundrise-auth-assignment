import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OwnerFooter } from './owner-footer';

describe('OwnerFooter', () => {
  let component: OwnerFooter;
  let fixture: ComponentFixture<OwnerFooter>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OwnerFooter],
    }).compileComponents();

    fixture = TestBed.createComponent(OwnerFooter);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
