package com.example;

import static org.junit.jupiter.api.Assertions.assertEquals;

import org.junit.jupiter.api.Test;

class AppTest {

    @Test
    void greetReturnsWorldMessageWhenNameBlank() {
        App app = new App();
        assertEquals("Hello, world!", app.greet(""));
    }

    @Test
    void greetReturnsPersonalizedMessage() {
        App app = new App();
        assertEquals("Hello, Dify!", app.greet("Dify"));
    }
}
