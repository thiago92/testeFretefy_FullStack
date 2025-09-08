import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RegiaoModalComponent } from './regiao-modal.component';

describe('RegiaoModalComponent', () => {
  let component: RegiaoModalComponent;
  let fixture: ComponentFixture<RegiaoModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ RegiaoModalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(RegiaoModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
