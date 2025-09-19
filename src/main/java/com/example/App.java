package com.example;

/**
 * Entry point for the sample application.
 */
public class App {
    /**
     * Simple greeting message.
     *
     * @param name recipient name
     * @return formatted greeting text
     */
    public String greet(String name) {
        if (name == null || name.isBlank()) {
            return "Hello, world!";
        }
        return "Hello, " + name + "!";
    }

    /**
     * Application main method.
     *
     * @param args command-line arguments
     */
    public static void main(String[] args) {
        App app = new App();
        String target = args.length > 0 ? args[0] : "world";
        System.out.println(app.greet(target));
    }
}
