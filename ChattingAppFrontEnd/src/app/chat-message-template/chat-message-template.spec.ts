import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ChatMessageTemplate } from './chat-message-template';

describe('ChatMessageTemplate', () => {
  let component: ChatMessageTemplate;
  let fixture: ComponentFixture<ChatMessageTemplate>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ChatMessageTemplate],
    }).compileComponents();

    fixture = TestBed.createComponent(ChatMessageTemplate);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
